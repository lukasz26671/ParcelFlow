import { Link, Outlet } from '@tanstack/react-router'
import { ArrowLeft } from 'lucide-react'
import type { ReactNode } from 'react'
import { ImpersonationBanner } from '@/components/ImpersonationBanner'
import { Button } from '@/components/ui/button'
import { useSession } from '@/features/session/SessionProvider'
import { useOperationsConnectionState } from '@/features/realtime/operations-hub'
import { cn } from '@/lib/utils'

type WorkstationShellProps = {
  title: string
  exitTo?: '/work' | '/'
  children?: ReactNode
}

/** Touch-first shell without office sidebar — Packing / Sorting workspaces. */
export function WorkstationShell({
  title,
  exitTo = '/work',
  children,
}: WorkstationShellProps) {
  const { session } = useSession()
  const hub = useOperationsConnectionState()

  return (
    <div className="pf-floor bg-background flex min-h-svh flex-col">
      <ImpersonationBanner />
      <header className="border-border sticky top-0 z-20 flex h-14 items-center gap-3 border-b px-3 backdrop-blur-sm md:px-4">
        <Button asChild variant="outline" size="sm" className="min-h-10 shrink-0 gap-2">
          <Link to={exitTo}>
            <ArrowLeft className="size-4" />
            Wyjście
          </Link>
        </Button>
        <div className="min-w-0 flex-1">
          <p className="font-heading truncate text-lg font-semibold tracking-wide">{title}</p>
          <p className="text-muted-foreground truncate text-xs">
            {session?.displayName ?? '—'}
            {session?.jobTitle ? ` · ${session.jobTitle}` : ''}
          </p>
        </div>
        <span
          className={cn(
            'rounded-md px-2 py-1 text-[11px] font-medium tabular-nums',
            hub === 'connected' && 'bg-emerald-600/15 text-emerald-800 dark:text-emerald-300',
            hub === 'reconnecting' && 'bg-amber-500/15 text-amber-800',
            (hub === 'disconnected' || hub === 'connecting') &&
              'bg-muted text-muted-foreground',
          )}
        >
          {hub === 'connected'
            ? 'Live'
            : hub === 'reconnecting'
              ? 'Ponowne…'
              : hub === 'connecting'
                ? 'Łączenie…'
                : 'Offline'}
        </span>
      </header>
      <main className="mx-auto flex w-full max-w-[1400px] flex-1 flex-col p-3 md:p-5">
        {children ?? <Outlet />}
      </main>
    </div>
  )
}
