import {
  createContext,
  useCallback,
  useContext,
  useMemo,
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
import type { DemoPersonaOption, Session } from './types'
import { canAccessPath } from './workspace-config'
import { Permissions } from './types'

type SessionContextValue = {
  session: Session | null
  isLoading: boolean
  isError: boolean
  hasPermission: (permission: string) => boolean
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
  const personaKey = loadDemoPersonaKey()
  const impersonationKey = loadImpersonationKey()

  const sessionQuery = useQuery({
    queryKey: ['session', personaKey, impersonationKey],
    queryFn: fetchSession,
    staleTime: 30_000,
    retry: 1,
  })

  const personasQuery = useQuery({
    queryKey: ['session', 'demo-personas', personaKey, impersonationKey],
    queryFn: fetchDemoPersonas,
    staleTime: 60_000,
    retry: false,
    enabled:
      !sessionQuery.isLoading &&
      !!sessionQuery.data?.isAuthenticated &&
      !sessionQuery.data.isImpersonating &&
      (sessionQuery.data.permissions ?? []).includes(Permissions.UsersManage),
  })

  const session = sessionQuery.data ?? null

  const reload = useCallback(() => {
    void queryClient.invalidateQueries()
    window.location.reload()
  }, [queryClient])

  const switchPersona = useCallback(
    (key: string) => {
      saveDemoPersonaKey(key)
      saveImpersonationKey(null)
      reload()
    },
    [reload],
  )

  const startImpersonation = useCallback(
    (key: string) => {
      saveImpersonationKey(key)
      reload()
    },
    [reload],
  )

  const stopImpersonation = useCallback(() => {
    saveImpersonationKey(null)
    reload()
  }, [reload])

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
