import { UserRoundCog } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { useSession } from '@/features/session/SessionProvider'

export function ImpersonationBanner() {
  const { session, stopImpersonation } = useSession()
  if (!session?.isImpersonating) return null

  return (
    <div
      role="status"
      className="bg-amber-600 text-white flex flex-wrap items-center justify-between gap-2 px-4 py-2 text-sm"
    >
      <p className="flex min-w-0 items-center gap-2">
        <UserRoundCog className="size-4 shrink-0" />
        <span className="truncate">
          Impersonacja: {session.displayName}
          {session.jobTitle ? ` (${session.jobTitle})` : ''}
          {session.impersonatorDisplayName
            ? ` — przez ${session.impersonatorDisplayName}`
            : ''}
        </span>
      </p>
      <Button
        type="button"
        size="sm"
        variant="secondary"
        className="shrink-0"
        onClick={() => stopImpersonation()}
      >
        Zakończ impersonację
      </Button>
    </div>
  )
}
