import { Link, useNavigate } from '@tanstack/react-router'
import { useEffect } from 'react'
import {
  ArrowRight,
  Building2,
  ClipboardList,
  PackageCheck,
  Truck,
  Workflow,
} from 'lucide-react'
import { Button } from '@/components/ui/button'
import { useSession } from '@/features/session/SessionProvider'
import {
  canAccessWorkspace,
  workspaces,
  type WorkspaceDef,
  type WorkspaceId,
} from '@/features/session/workspace-config'
import { cn } from '@/lib/utils'

const workspaceMeta: Record<
  WorkspaceId,
  { icon: typeof PackageCheck; tone: string; kind: 'floor' | 'desk' }
> = {
  packing: {
    icon: PackageCheck,
    tone: 'bg-[var(--pf-signal)]/12 text-[var(--pf-signal)]',
    kind: 'floor',
  },
  sorting: {
    icon: Workflow,
    tone: 'bg-sky-500/12 text-sky-800 dark:text-sky-300',
    kind: 'floor',
  },
  shipping: {
    icon: Truck,
    tone: 'bg-amber-500/15 text-amber-900 dark:text-amber-200',
    kind: 'floor',
  },
  office: {
    icon: Building2,
    tone: 'bg-muted text-foreground',
    kind: 'desk',
  },
  supervisor: {
    icon: ClipboardList,
    tone: 'bg-[oklch(0.45_0.04_255)]/10 text-[oklch(0.35_0.05_255)] dark:text-[oklch(0.85_0.03_255)]',
    kind: 'desk',
  },
}

function WorkspaceRow({ workspace }: { workspace: WorkspaceDef }) {
  const meta = workspaceMeta[workspace.id]
  const Icon = meta.icon
  return (
    <Link
      to={workspace.path}
      className={cn(
        'group border-border/80 hover:bg-accent/40 focus-visible:ring-ring flex min-h-16 items-center gap-4 border-b px-1 py-4 transition-colors outline-none focus-visible:ring-2',
        'last:border-b-0',
      )}
    >
      <span
        className={cn(
          'flex size-12 shrink-0 items-center justify-center rounded-xl',
          meta.tone,
        )}
      >
        <Icon className="size-5" aria-hidden />
      </span>
      <span className="min-w-0 flex-1">
        <span className="font-heading block text-xl font-semibold tracking-wide">
          {workspace.label}
        </span>
        <span className="text-muted-foreground block text-sm leading-snug">
          {workspace.description}
        </span>
      </span>
      <ArrowRight className="text-muted-foreground group-hover:text-primary size-5 shrink-0 transition-transform group-hover:translate-x-0.5" />
    </Link>
  )
}

export function WorkPage() {
  const navigate = useNavigate()
  const { session } = useSession()
  const available = workspaces.filter((ws) =>
    canAccessWorkspace(ws, session?.permissions ?? []),
  )
  const floor = available.filter((ws) => workspaceMeta[ws.id].kind === 'floor')
  const desk = available.filter((ws) => workspaceMeta[ws.id].kind === 'desk')

  useEffect(() => {
    if (available.length === 1) {
      void navigate({ to: available[0]!.path })
    }
  }, [available, navigate])

  if (available.length === 0) {
    return (
      <div className="mx-auto flex w-full max-w-lg flex-col gap-6 pt-4">
        <header className="space-y-2">
          <h1 className="font-heading text-4xl font-bold tracking-wide">Workspace</h1>
          <p className="text-muted-foreground text-sm">
            Brak obszarów dla tej sesji. Potrzebujesz innych uprawnień.
          </p>
        </header>
        <Button asChild className="w-fit">
          <Link to="/settings">Ustawienia</Link>
        </Button>
      </div>
    )
  }

  if (available.length === 1) {
    return (
      <p className="text-muted-foreground pt-8 text-center text-sm">
        Przekierowanie do {available[0]!.label}…
      </p>
    )
  }

  return (
    <div className="mx-auto grid w-full max-w-2xl gap-10 pt-2 pb-8">
      <header className="space-y-3 border-b border-border/70 pb-6">
        <p className="text-muted-foreground text-xs font-medium tracking-[0.14em] uppercase">
          ParcelFlow
        </p>
        <h1 className="font-heading text-[clamp(2.25rem,5vw,3rem)] leading-none font-bold tracking-wide">
          Gdzie pracujesz?
        </h1>
        <p className="text-muted-foreground max-w-md text-sm leading-relaxed">
          {session?.displayName ? (
            <>
              <span className="text-foreground font-medium">{session.displayName}</span>
              {session.jobTitle ? ` · ${session.jobTitle}` : ''} — wybierz stanowisko albo biuro.
            </>
          ) : (
            'Wybierz obszar zgodny z uprawnieniami sesji.'
          )}
        </p>
      </header>

      {floor.length > 0 ? (
        <section className="grid gap-1">
          <h2 className="text-muted-foreground mb-1 text-xs font-medium tracking-[0.12em] uppercase">
            Hala
          </h2>
          <div className="border-border/80 border-t">
            {floor.map((ws) => (
              <WorkspaceRow key={ws.id} workspace={ws} />
            ))}
          </div>
        </section>
      ) : null}

      {desk.length > 0 ? (
        <section className="grid gap-1">
          <h2 className="text-muted-foreground mb-1 text-xs font-medium tracking-[0.12em] uppercase">
            Biurko
          </h2>
          <div className="border-border/80 border-t">
            {desk.map((ws) => (
              <WorkspaceRow key={ws.id} workspace={ws} />
            ))}
          </div>
        </section>
      ) : null}
    </div>
  )
}
