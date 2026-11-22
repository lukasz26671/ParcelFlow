import { Link, useNavigate } from '@tanstack/react-router'
import { useEffect, useMemo } from 'react'
import { ChevronRight } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Separator } from '@/components/ui/separator'
import { useSession } from '@/features/session/SessionProvider'
import {
  canAccessWorkspace,
  workspaces,
  type WorkspaceDef,
  type WorkspaceId,
} from '@/features/session/workspace-config'
import { cn } from '@/lib/utils'

const floorIds: WorkspaceId[] = ['packing', 'sorting', 'shipping']
const deskIds: WorkspaceId[] = ['office', 'supervisor']

function WorkspaceRow({ workspace }: { workspace: WorkspaceDef }) {
  return (
    <Link
      to={workspace.path}
      className={cn(
        'hover:bg-muted/50 focus-visible:ring-ring flex min-h-12 items-center gap-3 py-3 outline-none focus-visible:ring-2',
      )}
    >
      <span className="min-w-0 flex-1">
        <span className="block text-sm font-medium">{workspace.label}</span>
        <span className="text-muted-foreground block text-xs leading-snug">
          {workspace.description}
        </span>
      </span>
      <ChevronRight className="text-muted-foreground size-4 shrink-0" aria-hidden />
    </Link>
  )
}

function WorkspaceSection({ title, items }: { title: string; items: WorkspaceDef[] }) {
  if (items.length === 0) return null
  return (
    <section>
      <h2 className="text-muted-foreground mb-1 text-xs font-medium tracking-wide uppercase">
        {title}
      </h2>
      <Separator />
      <div className="divide-border divide-y">
        {items.map((ws) => (
          <WorkspaceRow key={ws.id} workspace={ws} />
        ))}
      </div>
    </section>
  )
}

export function WorkPage() {
  const navigate = useNavigate()
  const { session } = useSession()
  const permissionKey = (session?.permissions ?? []).join('|')

  const available = useMemo(() => {
    const permissions = permissionKey ? permissionKey.split('|') : []
    return workspaces.filter((ws) => canAccessWorkspace(ws, permissions))
  }, [permissionKey])

  const floor = useMemo(
    () => available.filter((ws) => floorIds.includes(ws.id)),
    [available],
  )
  const desk = useMemo(
    () => available.filter((ws) => deskIds.includes(ws.id)),
    [available],
  )

  const solePath = available.length === 1 ? available[0]!.path : null

  useEffect(() => {
    if (!solePath) return
    void navigate({ to: solePath })
  }, [solePath, navigate])

  if (available.length === 0) {
    return (
      <div className="mx-auto flex w-full max-w-lg flex-col gap-4 pt-2">
        <h1 className="text-lg font-semibold">Obszar pracy</h1>
        <p className="text-muted-foreground text-sm">
          Brak dostępnych obszarów dla tej sesji.
        </p>
        <Button asChild className="w-fit" size="sm">
          <Link to="/settings">Ustawienia</Link>
        </Button>
      </div>
    )
  }

  if (solePath) {
    return (
      <p className="text-muted-foreground pt-8 text-center text-sm">
        Przekierowanie…
      </p>
    )
  }

  return (
    <div className="mx-auto grid w-full max-w-xl gap-8 pt-1 pb-6">
      <header className="space-y-1">
        <h1 className="text-lg font-semibold">Obszar pracy</h1>
        <p className="text-muted-foreground text-sm">
          {session?.displayName
            ? `${session.displayName}${session.jobTitle ? ` · ${session.jobTitle}` : ''}`
            : 'Wybierz dostępny obszar.'}
        </p>
      </header>
      <WorkspaceSection title="Hala" items={floor} />
      <WorkspaceSection title="Biurko" items={desk} />
    </div>
  )
}
