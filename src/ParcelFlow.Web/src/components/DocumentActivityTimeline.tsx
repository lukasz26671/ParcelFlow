import { useQuery } from '@tanstack/react-query'
import { fetchAuditEntries, type AuditEntry } from '@/features/audit/api'
import { FeedListSkeleton } from '@/components/skeletons'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { humanizePascal, statusLabel } from '@/lib/status'
import { formatDateTime } from '@/lib/format'
import { cn } from '@/lib/utils'

const entityTypePl: Record<string, string> = {
  Order: 'Zamówienie',
  Package: 'Paczka',
  Shipment: 'Wysyłka',
  ExceptionCase: 'Incydent',
  Customer: 'Klient',
  Product: 'Produkt',
  ConveyorLine: 'Linia sortująca',
}

type DocumentActivityTimelineProps = {
  entityType: string
  entityId: string
  className?: string
  pageSize?: number
}

function actionLabel(action: string) {
  return statusLabel(action) !== humanizePascal(action) ? statusLabel(action) : humanizePascal(action)
}

function entityLabel(type: string) {
  return entityTypePl[type] ?? humanizePascal(type)
}

function EntryRow({ entry }: { entry: AuditEntry }) {
  return (
    <li className="relative pl-5">
      <span
        className="bg-primary absolute top-1.5 left-0 size-2 rounded-full"
        aria-hidden
      />
      <div className="flex flex-wrap items-baseline justify-between gap-2">
        <p className="text-sm font-medium">
          {entityLabel(entry.entityType)} · {actionLabel(entry.action)}
        </p>
        <time className="text-muted-foreground text-xs tabular-nums">
          {formatDateTime(entry.occurredAtUtc)}
        </time>
      </div>
      <p className="text-muted-foreground text-sm leading-snug">{entry.summary}</p>
    </li>
  )
}

/** Shows real append-only audit events for one business document. */
export function DocumentActivityTimeline({
  entityType,
  entityId,
  className,
  pageSize = 20,
}: DocumentActivityTimelineProps) {
  const { hasPermission } = useSession()
  const canReadAudit = hasPermission(Permissions.SystemRead)

  const query = useQuery({
    queryKey: ['audit', entityType, entityId, pageSize],
    queryFn: () => fetchAuditEntries({ entityType, entityId, page: 1, pageSize }),
    enabled: canReadAudit && !!entityType && !!entityId,
    meta: { suppressGlobalError: true },
  })

  if (!canReadAudit) return null

  return (
    <div className={cn('grid gap-3', className)}>
      <div>
        <h3 className="font-heading text-base font-semibold tracking-wide">Aktywność</h3>
        <p className="text-muted-foreground text-xs">
          Zdarzenia biznesowe z dziennika audytu — bez logów diagnostycznych.
        </p>
      </div>
      {query.isLoading ? <FeedListSkeleton rows={4} /> : null}
      {query.isError ? (
        <Alert variant="destructive">
          <AlertTitle>Nie udało się pobrać aktywności</AlertTitle>
          <AlertDescription>
            {query.error instanceof Error ? query.error.message : 'Nieznany błąd.'}
          </AlertDescription>
        </Alert>
      ) : null}
      {!query.isLoading && !query.isError && (query.data?.items.length ?? 0) === 0 ? (
        <p className="text-muted-foreground text-sm">Brak zdarzeń dla tego dokumentu.</p>
      ) : null}
      {(query.data?.items.length ?? 0) > 0 ? (
        <ol className="border-border relative space-y-3 border-l pl-1">
          {query.data!.items.map((entry) => (
            <EntryRow key={entry.id} entry={entry} />
          ))}
        </ol>
      ) : null}
    </div>
  )
}
