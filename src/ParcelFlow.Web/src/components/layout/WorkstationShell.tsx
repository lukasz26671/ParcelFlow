import { Link, Outlet } from '@tanstack/react-router'
import { ArrowLeft, Settings } from 'lucide-react'
import type { ReactNode } from 'react'
import { ImpersonationBanner } from '@/components/ImpersonationBanner'
import { Button } from '@/components/ui/button'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import { useSession } from '@/features/session/SessionProvider'
import { useOperationsConnectionState } from '@/features/realtime/operations-hub'
import { cn } from '@/lib/utils'

type WorkstationShellProps = {
  title: string
  exitTo?: '/work' | '/' | '/work/shipping'
  children?: ReactNode
}

export function WorkstationShell({
  title,
  exitTo = '/work',
  children,
}: WorkstationShellProps) {
  const { session } = useSession()
  useDocumentTitle(title)
  const hub = useOperationsConnectionState()

  return (
    <div className="pf-floor bg-background flex min-h-svh flex-col">
      <ImpersonationBanner />
      <header className="border-border bg-background sticky top-0 z-20 flex h-14 items-center gap-3 border-b px-3 md:px-4">
        <Button asChild variant="outline" size="sm" className="min-h-11 shrink-0 gap-2">
          <Link to={exitTo}>
            <ArrowLeft className="size-4" />
            Wyjście
          </Link>
        </Button>
        <div className="min-w-0 flex-1">
          <p className="truncate text-base font-semibold">{title}</p>
          <p className="text-muted-foreground truncate text-xs">
            {session?.displayName ?? '-'}
            {session?.jobTitle ? ` · ${session.jobTitle}` : ''}
          </p>
        </div>
        <span
          className={cn(
            'rounded-md px-2 py-1 text-[11px] font-medium tabular-nums',
            hub === 'connected' && 'bg-[var(--pf-signal)]/15 text-[var(--pf-signal)]',
            hub === 'reconnecting' && 'bg-[var(--pf-warn)]/20 text-foreground',
            (hub === 'disconnected' || hub === 'connecting') &&
              'bg-muted text-muted-foreground',
          )}
        >
          {hub === 'connected'
            ? 'Na żywo'
            : hub === 'reconnecting'
              ? 'Ponowne…'
              : hub === 'connecting'
                ? 'Łączenie…'
                : 'Offline'}
        </span>
        <Button asChild variant="ghost" size="icon" className="size-11 shrink-0" title="Ustawienia">
          <Link to="/settings" aria-label="Ustawienia">
            <Settings className="size-4" />
          </Link>
        </Button>
      </header>
      <main className="mx-auto flex w-full max-w-[1400px] flex-1 flex-col p-3 md:p-5">
        {children ?? <Outlet />}
      </main>
    </div>
  )
}
