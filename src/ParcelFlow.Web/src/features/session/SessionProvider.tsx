import {
  createContext,
  useCallback,
  useContext,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { fetchDemoPersonas, fetchSession } from './api'
import {
  loadDemoPersonaKey,
  loadImpersonationKey,
  saveDemoPersonaKey,
  saveImpersonationKey,
} from '@/lib/demo-persona'
import { queryKeys } from '@/lib/query-keys'
import type { DemoPersonaOption, Permission, Session } from './types'
import { canAccessPath, markPendingHomeRedirect } from './workspace-config'
import { Permissions } from './types'

type SessionContextValue = {
  session: Session | null
  isLoading: boolean
  isError: boolean
  hasPermission: (permission: Permission) => boolean
  canAccess: (pathname: string) => boolean
  canImpersonate: boolean
  demoPersonas: DemoPersonaOption[]
  personaKey: string
  impersonationKey: string | null
  switchPersona: (key: string) => void
  startImpersonation: (key: string) => void
  stopImpersonation: () => void
  refresh: () => Promise<void>
}

const SessionContext = createContext<SessionContextValue | null>(null)

export function SessionProvider({ children }: { children: ReactNode }) {
  const queryClient = useQueryClient()
  // Bump after persona/impersonation writes so we re-read localStorage without a hard reload
  // (HybridWebView 404s on deep-path window.location.reload).
  const [authEpoch, setAuthEpoch] = useState(0)
  const personaKey = loadDemoPersonaKey()
  const impersonationKey = loadImpersonationKey()

  const sessionQuery = useQuery({
    queryKey: queryKeys.session(personaKey, impersonationKey, authEpoch),
    queryFn: fetchSession,
    staleTime: 30_000,
    retry: 1,
  })

  const personasQuery = useQuery({
    queryKey: [...queryKeys.personas, personaKey, impersonationKey, authEpoch],
    queryFn: fetchDemoPersonas,
    staleTime: 60_000,
    retry: false,
    // Soft persona switch is a demo login tool - any authenticated demo session may list personas.
    // Impersonation UI stays gated by Users.Manage below.
    enabled:
      !sessionQuery.isLoading &&
      !!sessionQuery.data?.isAuthenticated &&
      (sessionQuery.data.authMode === 'development-demo' || import.meta.env.DEV),
  })

  const session = sessionQuery.data ?? null

  const applyAuthChange = useCallback(() => {
    markPendingHomeRedirect()
    void queryClient.cancelQueries()
    queryClient.clear()
    setAuthEpoch((value) => value + 1)
  }, [queryClient])

  const switchPersona = useCallback(
    (key: string) => {
      saveDemoPersonaKey(key)
      saveImpersonationKey(null)
      applyAuthChange()
    },
    [applyAuthChange],
  )

  const startImpersonation = useCallback(
    (key: string) => {
      saveImpersonationKey(key)
      applyAuthChange()
    },
    [applyAuthChange],
  )

  const stopImpersonation = useCallback(() => {
    saveImpersonationKey(null)
    applyAuthChange()
  }, [applyAuthChange])

  const refresh = useCallback(async () => {
    await queryClient.invalidateQueries({ queryKey: ['session'] })
  }, [queryClient])

  const value = useMemo<SessionContextValue>(() => {
    const permissions = session?.permissions ?? []
    const realCanManage =
      !session?.isImpersonating && permissions.includes(Permissions.UsersManage)
    return {
      session,
      isLoading: sessionQuery.isLoading,
      isError: sessionQuery.isError,
      hasPermission: (permission) => permissions.includes(permission),
      canAccess: (pathname) => canAccessPath(pathname, permissions),
      canImpersonate: realCanManage,
      demoPersonas: personasQuery.data ?? [],
      personaKey,
      impersonationKey,
      switchPersona,
      startImpersonation,
      stopImpersonation,
      refresh,
    }
  }, [
    session,
    sessionQuery.isLoading,
    sessionQuery.isError,
    personasQuery.data,
    personaKey,
    impersonationKey,
    switchPersona,
    startImpersonation,
    stopImpersonation,
    refresh,
  ])

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>
}

export function useSession() {
  const ctx = useContext(SessionContext)
  if (!ctx) throw new Error('useSession must be used within SessionProvider')
  return ctx
}

export function useOptionalSession() {
  return useContext(SessionContext)
}
