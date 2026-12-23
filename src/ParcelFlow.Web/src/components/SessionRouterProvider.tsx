import { useEffect, type ReactNode } from 'react'
import { RouterProvider } from '@tanstack/react-router'
import { useSession } from '@/features/session/SessionProvider'
import {
  consumePendingHomeRedirect,
  defaultLandingPath,
} from '@/features/session/workspace-config'
import { consumeRestoredPath } from '@/lib/hybrid-webview'
import { router } from '@/router'

/** Keeps TanStack Router context in sync with trusted /api/session. */
export function SessionRouterProvider({ children: _children }: { children?: ReactNode }) {
  const { session, isLoading } = useSession()

  useEffect(() => {
    router.update({
      context: {
        session,
        sessionLoading: isLoading,
      },
    })

    if (!isLoading && session && consumePendingHomeRedirect()) {
      const to = defaultLandingPath(session.permissions ?? [])
      void router.navigate({ to, replace: true })
      return
    }

    void router.invalidate()
  }, [session, isLoading])

  useEffect(() => {
    const restored = consumeRestoredPath()
    if (!restored || restored === '/' || restored.startsWith('/index.html')) return
    router.history.replace(restored)
  }, [])

  if (isLoading && !session) {
    return (
      <div
        className="text-muted-foreground flex min-h-svh items-center justify-center gap-2 text-sm"
        role="status"
        aria-live="polite"
      >
        <span
          className="border-primary/70 border-t-primary size-4 animate-spin rounded-full border-2"
          aria-hidden="true"
        />
        Ładowanie sesji…
      </div>
    )
  }

  return <RouterProvider router={router} context={{ session, sessionLoading: isLoading }} />
}
