import { Link } from '@tanstack/react-router'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ArrowRight, History, LayoutGrid, MoreHorizontal, Workflow } from 'lucide-react'
import { toast } from 'sonner'
import { EntityLink } from '@/components/EntityLink'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { Skeleton } from '@/components/ui/skeleton'
import { FeedListSkeleton } from '@/components/skeletons'
import { fetchAuditEntries } from '@/features/audit/api'
import { fetchConveyorLines, setConveyorStatus } from '@/features/conveyors/api'
import {
  useOperationsConnectionState,
  type HubConnectionState,
} from '@/features/realtime/operations-hub'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { getErrorMessage } from '@/lib/api/errors'
import { formatDateTime } from '@/lib/format'
import { statusLabel } from '@/lib/status'
import { cn } from '@/lib/utils'

const statuses = ['Offline', 'Idle', 'Running', 'Faulted'] as const

function hubBadge(state: HubConnectionState) {
  switch (state) {
    case 'connected':
      return {
        label: 'Na żywo',
        className: 'border-transparent bg-[var(--pf-signal)]/15 text-[var(--pf-signal)]',
      }
    case 'reconnecting':
      return {
        label: 'Ponowne łączenie…',
        className: 'border-transparent bg-[var(--pf-warn)]/20 text-foreground',
      }
    case 'connecting':
      return { label: 'Łączenie…', className: 'bg-muted text-muted-foreground' }
    default:
      return { label: 'Brak połączenia', className: 'bg-muted text-muted-foreground' }
  }
}

function zoneCountLabel(n: number) {
  if (n === 1) return '1 strefa'
  const last = n % 10
  const teen = n % 100 >= 12 && n % 100 <= 14
  return last >= 2 && last <= 4 && !teen ? `${n} strefy` : `${n} stref`
}

function StatTile({
  label,
  value,
  loading,
  tone,
}: {
  label: string
  value: number
  loading: boolean
  tone?: 'ok' | 'bad'
}) {
  return (
    <Card className="gap-1 py-4">
      <CardContent className="grid gap-1 px-4">
        <p className="text-muted-foreground text-xs">{label}</p>
        {loading ? (
          <Skeleton className="h-8 w-12" />
        ) : (
          <p
            className={cn(
              'text-3xl font-semibold tabular-nums',
              tone === 'ok' && value > 0 && 'text-[var(--pf-signal)]',
              tone === 'bad' && value > 0 && 'text-destructive',
            )}
          >
            {value}
          </p>
        )}
      </CardContent>
    </Card>
  )
}

export function ConveyorsPage() {
  const queryClient = useQueryClient()
  const { hasPermission } = useSession()
  const canReadAudit = hasPermission(Permissions.SystemRead)
  const hubState = useOperationsConnectionState()
  const hub = hubBadge(hubState)

  const linesQuery = useQuery({ queryKey: ['conveyors'], queryFn: fetchConveyorLines })
  const auditQuery = useQuery({
    queryKey: ['audit', 'recent'],
    queryFn: () => fetchAuditEntries({ page: 1, pageSize: 10 }),
    enabled: canReadAudit,
    meta: { suppressGlobalError: true },
  })

  const statusMutation = useMutation({
    mutationFn: ({ id, status }: { id: string; status: string }) => setConveyorStatus(id, status),
    meta: { suppressGlobalError: true },
    onSuccess: async (line) => {
      toast.success(`${line.name}: ${statusLabel(line.status)}`)
      await queryClient.invalidateQueries({ queryKey: ['conveyors'] })
      await queryClient.invalidateQueries({ queryKey: ['audit'] })
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, 'Operacja nie powiodła się.'))
    },
  })

  const lines = linesQuery.data ?? []
  const runningCount = lines.filter((l) => l.status === 'Running').length
  const faultedCount = lines.filter((l) => l.status === 'Faulted').length
  const loading = linesQuery.isLoading

  return (
    <div className="mx-auto grid w-full max-w-[1200px] gap-4">
      <PageHeader
        title="Sortownia"
        description="Podgląd linii przenośnika i zdarzeń. Sortowanie paczek wykonasz na stanowisku tabletowym."
        actions={
          <Badge variant="outline" className={cn('h-7 px-2.5', hub.className)}>
            {hub.label}
          </Badge>
        }
      />

      {(hubState === 'reconnecting' || hubState === 'disconnected') && (
        <Alert>
          <AlertTitle>
            {hubState === 'reconnecting'
              ? 'Połączenie na żywo jest niestabilne'
              : 'Brak połączenia na żywo'}
          </AlertTitle>
          <AlertDescription className="flex flex-wrap items-center gap-3">
            Dane są pobierane normalnie, ale mogą się odświeżać z opóźnieniem.
            <Button
              type="button"
              size="sm"
              variant="outline"
              onClick={() => {
                void queryClient.invalidateQueries({ queryKey: ['conveyors'] })
                void queryClient.invalidateQueries({ queryKey: ['audit'] })
              }}
            >
              Odśwież teraz
            </Button>
          </AlertDescription>
        </Alert>
      )}

      <Card className="border-primary/30 bg-primary/5">
        <CardContent className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div className="flex items-start gap-4">
            <span className="bg-primary text-primary-foreground grid size-14 shrink-0 place-items-center rounded-2xl">
              <LayoutGrid className="size-7" />
            </span>
            <div className="grid gap-1">
              <h2 className="text-lg font-semibold">Stanowisko sortowni</h2>
              <p className="text-muted-foreground max-w-xl text-sm">
                Pełnoekranowy tryb tabletowy: skan paczki, wybór strefy i sterowanie liniami
                dużymi przyciskami.
              </p>
            </div>
          </div>
          <Button asChild size="lg" className="h-14 shrink-0 gap-2 px-6 text-base">
            <Link to="/work/sorting">
              Otwórz tryb tabletowy
              <ArrowRight className="size-5" />
            </Link>
          </Button>
        </CardContent>
      </Card>

      <div className="grid grid-cols-3 gap-3">
        <StatTile label="Linie łącznie" value={lines.length} loading={loading} />
        <StatTile label="W pracy" value={runningCount} loading={loading} tone="ok" />
        <StatTile label="Awarie" value={faultedCount} loading={loading} tone="bad" />
      </div>

      <Card>
        <CardHeader className="border-b [.border-b]:pb-3">
          <CardTitle>Linie przenośnika</CardTitle>
          <CardDescription>Zmień status linii z menu przy wybranej pozycji.</CardDescription>
        </CardHeader>
        <CardContent className="grid gap-3 pt-4">
          {loading ? (
            <div className="grid gap-3 sm:grid-cols-2">
              <Skeleton className="h-20 rounded-xl" />
              <Skeleton className="h-20 rounded-xl" />
            </div>
          ) : null}
          {linesQuery.isError ? (
            <Alert variant="destructive">
              <AlertTitle>Nie udało się pobrać linii</AlertTitle>
              <AlertDescription className="flex flex-wrap items-center gap-2">
                {getErrorMessage(linesQuery.error)}
                <Button type="button" size="sm" variant="outline" onClick={() => void linesQuery.refetch()}>
                  Ponów
                </Button>
              </AlertDescription>
            </Alert>
          ) : null}
          {linesQuery.isSuccess && lines.length === 0 ? (
            <OperationalEmptyState
              variant="embedded"
              icon={<Workflow />}
              title="Brak linii"
              description="Nie skonfigurowano jeszcze żadnej linii przenośnika."
            />
          ) : null}
          {linesQuery.isSuccess && lines.length > 0 ? (
            <div className="grid gap-3 sm:grid-cols-2">
              {lines.map((line) => (
                <div
                  key={line.id}
                  className={cn(
                    'border-border flex items-center justify-between gap-3 rounded-xl border p-4',
                    line.status === 'Faulted' && 'border-destructive/40 bg-destructive/5',
                  )}
                >
                  <div className="min-w-0">
                    <p className="truncate font-medium">{line.name}</p>
                    <p className="text-muted-foreground text-xs tabular-nums">
                      {line.code} · {zoneCountLabel(line.zoneCount)}
                    </p>
                  </div>
                  <div className="flex shrink-0 items-center gap-2">
                    <StatusBadge status={line.status} />
                    <DropdownMenu>
                      <DropdownMenuTrigger asChild>
                        <Button
                          type="button"
                          variant="ghost"
                          size="icon-sm"
                          disabled={statusMutation.isPending}
                          aria-label={`Zmień status: ${line.name}`}
                        >
                          <MoreHorizontal className="size-4" />
                        </Button>
                      </DropdownMenuTrigger>
                      <DropdownMenuContent align="end">
                        {statuses.map((status) => (
                          <DropdownMenuItem
                            key={status}
                            disabled={line.status === status}
                            onClick={() => statusMutation.mutate({ id: line.id, status })}
                          >
                            {statusLabel(status)}
                          </DropdownMenuItem>
                        ))}
                      </DropdownMenuContent>
                    </DropdownMenu>
                  </div>
                </div>
              ))}
            </div>
          ) : null}
        </CardContent>
      </Card>

      {canReadAudit ? (
        <Card>
          <CardHeader className="border-b [.border-b]:pb-3">
            <CardTitle>Ostatnie zdarzenia</CardTitle>
            <CardDescription>Dziennik operacji na liniach i paczkach.</CardDescription>
          </CardHeader>
          <CardContent className="pt-4">
            {auditQuery.isLoading ? <FeedListSkeleton rows={4} /> : null}
            {auditQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Nie udało się pobrać dziennika zdarzeń</AlertTitle>
                <AlertDescription>{getErrorMessage(auditQuery.error)}</AlertDescription>
              </Alert>
            ) : null}
            {auditQuery.isSuccess && (auditQuery.data?.items.length ?? 0) === 0 ? (
              <OperationalEmptyState
                variant="embedded"
                icon={<History />}
                title="Brak zdarzeń"
                description="Wpisy pojawią się po pierwszych operacjach na liniach."
              />
            ) : null}
            {auditQuery.isSuccess && (auditQuery.data?.items.length ?? 0) > 0 ? (
              <ul className="divide-border divide-y text-sm">
                {(auditQuery.data?.items ?? []).map((entry) => (
                  <li key={entry.id} className="py-2.5 first:pt-0 last:pb-0">
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <span className="font-medium">
                        {entry.entityType === 'ExceptionCase' ? 'Incydent' : entry.entityType}
                        {' · '}
                        {statusLabel(entry.action)}
                      </span>
                      <span className="text-muted-foreground text-xs tabular-nums">
                        {formatDateTime(entry.occurredAtUtc)}
                      </span>
                    </div>
                    <p className="text-muted-foreground">{entry.summary}</p>
                    {entry.entityType === 'Package' && entry.entityId ? (
                      <p className="mt-1 text-xs">
                        <EntityLink kind="packages" id={entry.entityId}>
                          Paczka
                        </EntityLink>
                      </p>
                    ) : null}
                    {entry.entityType === 'Order' && entry.entityId ? (
                      <p className="mt-1 text-xs">
                        <EntityLink kind="orders" id={entry.entityId}>
                          Zamówienie
                        </EntityLink>
                      </p>
                    ) : null}
                  </li>
                ))}
              </ul>
            ) : null}
          </CardContent>
        </Card>
      ) : null}
    </div>
  )
}
