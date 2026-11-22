import { useMemo, useState } from 'react'
import { Link } from '@tanstack/react-router'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { LayoutGrid } from 'lucide-react'
import { toast } from 'sonner'
import { EntityLink } from '@/components/EntityLink'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Label } from '@/components/ui/label'
import { BlockCardsSkeleton, FeedListSkeleton } from '@/components/skeletons'
import { LookupCombobox } from '@/components/LookupCombobox'
import { fetchAuditEntries } from '@/features/audit/api'
import {
  fetchConveyorLines,
  setConveyorStatus,
  simulateSort,
} from '@/features/conveyors/api'
import {
  useOperationsConnectionState,
  type HubConnectionState,
} from '@/features/realtime/operations-hub'
import { fetchPackageLookups, fetchSortingZoneLookups } from '@/features/shipments/api'
import { isApiProblemError } from '@/lib/api/errors'
import { statusLabel } from '@/lib/status'
import { cn } from '@/lib/utils'

const statuses = ['Offline', 'Idle', 'Running', 'Faulted'] as const

function hubBadge(state: HubConnectionState) {
  switch (state) {
    case 'connected':
      return { label: 'Na żywo', className: 'border-transparent bg-[var(--pf-signal)]/15 text-[var(--pf-signal)]' }
    case 'reconnecting':
      return { label: 'Ponowne łączenie…', className: 'border-transparent bg-[var(--pf-warn)]/20 text-foreground' }
    case 'connecting':
      return { label: 'Łączenie…', className: 'bg-muted text-muted-foreground' }
    default:
      return { label: 'Offline (odśwież ręcznie)', className: 'bg-muted text-muted-foreground' }
  }
}

export function ConveyorsPage() {
  const queryClient = useQueryClient()
  const hubState = useOperationsConnectionState()
  const hub = hubBadge(hubState)
  const [packageId, setPackageId] = useState('')
  const [zoneId, setZoneId] = useState('')

  const linesQuery = useQuery({ queryKey: ['conveyors'], queryFn: fetchConveyorLines })
  const packagesQuery = useQuery({
    queryKey: ['lookups', 'packages'],
    queryFn: fetchPackageLookups,
  })
  const zonesQuery = useQuery({
    queryKey: ['lookups', 'sorting-zones'],
    queryFn: fetchSortingZoneLookups,
  })
  const auditQuery = useQuery({
    queryKey: ['audit', 'recent'],
    queryFn: () => fetchAuditEntries({ page: 1, pageSize: 20 }),
  })

  const statusMutation = useMutation({
    mutationFn: ({ id, status }: { id: string; status: string }) => setConveyorStatus(id, status),
    onSuccess: async (line) => {
      toast.success(`${line.name}: ${statusLabel(line.status)}`)
      await queryClient.invalidateQueries({ queryKey: ['conveyors'] })
      await queryClient.invalidateQueries({ queryKey: ['audit'] })
    },
    onError: (error) => {
      toast.error(isApiProblemError(error) ? (error.problem.detail ?? error.message) : 'Błąd')
    },
  })

  const sortMutation = useMutation({
    mutationFn: () => simulateSort(packageId, zoneId),
    onSuccess: async (result) => {
      toast.success(`${result.packageNumber} → ${result.sortingZoneCode}`)
      setPackageId('')
      await queryClient.invalidateQueries({ queryKey: ['packages'] })
      await queryClient.invalidateQueries({ queryKey: ['shipments'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'packages'] })
      await queryClient.invalidateQueries({ queryKey: ['audit'] })
      await queryClient.invalidateQueries({ queryKey: ['reports'] })
    },
    onError: (error) => {
      toast.error(isApiProblemError(error) ? (error.problem.detail ?? error.message) : 'Błąd')
    },
  })

  const packageOptions = useMemo(
    () =>
      (packagesQuery.data ?? []).map((p) => ({
        value: p.id,
        label: `${p.packageNumber} — ${p.orderNumber}`,
      })),
    [packagesQuery.data],
  )
  const zoneOptions = useMemo(
    () =>
      (zonesQuery.data ?? []).map((z) => ({
        value: z.id,
        label: `${z.code} — ${z.name}`,
      })),
    [zonesQuery.data],
  )

  const lines = linesQuery.data ?? []
  const runningCount = lines.filter((l) => l.status === 'Running').length
  const faultedCount = lines.filter((l) => l.status === 'Faulted').length
  const anyRunning = runningCount > 0

  return (
    <div className="grid gap-5">
      <PageHeader
        title="Sortownia"
        description="Symulator linii sortujących w aplikacji — bez integracji PLC/sprzętu."
        actions={
          <div className="flex flex-wrap items-center gap-2">
            <Button asChild variant="outline" size="sm" className="gap-2">
              <Link to="/work/sorting">
                <LayoutGrid className="size-4" />
                Tryb tablet
              </Link>
            </Button>
            <Badge variant="outline" className={cn('h-7 px-2.5', hub.className)}>
              SignalR · {hub.label}
            </Badge>
          </div>
        }
      />

      {(hubState === 'reconnecting' || hubState === 'disconnected') && (
        <Alert>
          <AlertTitle>
            {hubState === 'reconnecting' ? 'Połączenie odświeżające jest niestabilne' : 'Brak połączenia na żywo'}
          </AlertTitle>
          <AlertDescription className="flex flex-wrap items-center gap-3">
            Dane REST nadal są źródłem prawdy.
            <Button
              type="button"
              size="sm"
              variant="outline"
              onClick={() => {
                void queryClient.invalidateQueries({ queryKey: ['conveyors'] })
                void queryClient.invalidateQueries({ queryKey: ['audit'] })
                void queryClient.invalidateQueries({ queryKey: ['lookups', 'packages'] })
              }}
            >
              Odśwież teraz
            </Button>
          </AlertDescription>
        </Alert>
      )}

      <div className="grid gap-3 sm:grid-cols-3">
        <Card size="sm" className="gap-1 py-3">
          <CardHeader className="px-4 pb-0">
            <CardDescription>Linie</CardDescription>
            <CardTitle className="tabular-nums">{lines.length}</CardTitle>
          </CardHeader>
        </Card>
        <Card size="sm" className="gap-1 py-3">
          <CardHeader className="px-4 pb-0">
            <CardDescription>W pracy</CardDescription>
            <CardTitle className="tabular-nums">{runningCount}</CardTitle>
          </CardHeader>
        </Card>
        <Card size="sm" className="gap-1 py-3">
          <CardHeader className="px-4 pb-0">
            <CardDescription>Awaria</CardDescription>
            <CardTitle className="tabular-nums">{faultedCount}</CardTitle>
          </CardHeader>
        </Card>
      </div>

      <div className="grid gap-5 xl:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Linie sortujące</CardTitle>
            <CardDescription>Ustaw status linii na hali (symulator).</CardDescription>
          </CardHeader>
          <CardContent className="grid gap-3">
            {linesQuery.isLoading ? <BlockCardsSkeleton count={2} /> : null}
            {linesQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Nie udało się pobrać linii</AlertTitle>
                <AlertDescription>
                  {linesQuery.error instanceof Error ? linesQuery.error.message : 'Nieznany błąd'}
                </AlertDescription>
              </Alert>
            ) : null}
            {lines.map((line) => {
              const unavailable = line.status === 'Offline' || line.status === 'Faulted'
              return (
                <div
                  key={line.id}
                  className={cn(
                    'border-border grid gap-3 rounded-xl border p-3',
                    unavailable && 'opacity-90',
                  )}
                >
                  <div className="flex items-center justify-between gap-2">
                    <div>
                      <p className="font-medium">{line.name}</p>
                      <p className="text-muted-foreground text-xs">
                        {line.code} · {line.zoneCount} stref
                      </p>
                    </div>
                    <StatusBadge status={line.status} />
                  </div>
                  {unavailable ? (
                    <p className="text-muted-foreground text-xs">
                      Linia niedostępna do sortowania — ustaw status „Praca”, zanim przypiszesz paczkę.
                    </p>
                  ) : null}
                  <div className="flex flex-wrap gap-2">
                    {statuses.map((status) => (
                      <Button
                        key={status}
                        type="button"
                        size="sm"
                        variant={line.status === status ? 'default' : 'outline'}
                        disabled={statusMutation.isPending}
                        onClick={() => statusMutation.mutate({ id: line.id, status })}
                      >
                        {statusMutation.isPending && line.status !== status
                          ? '…'
                          : statusLabel(status)}
                      </Button>
                    ))}
                  </div>
                </div>
              )
            })}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Przypisz do strefy</CardTitle>
            <CardDescription>
              Paczka trafia na sortowanie; strefa łączy się z aktywną wysyłką.
            </CardDescription>
          </CardHeader>
          <CardContent className="grid gap-4">
            {!anyRunning ? (
              <Alert>
                <AlertTitle>Brak linii w pracy</AlertTitle>
                <AlertDescription>
                  Uruchom co najmniej jedną linię (status „Praca”), zanim przypiszesz paczkę.
                </AlertDescription>
              </Alert>
            ) : null}
            <div className="grid gap-2">
              <Label>Paczka</Label>
              <LookupCombobox
                value={packageId}
                onChange={setPackageId}
                options={packageOptions}
                placeholder="Wybierz paczkę…"
              />
            </div>
            <div className="grid gap-2">
              <Label>Strefa</Label>
              <LookupCombobox
                value={zoneId}
                onChange={setZoneId}
                options={zoneOptions}
                placeholder="Wybierz strefę…"
              />
            </div>
            <Button
              type="button"
              disabled={!packageId || !zoneId || sortMutation.isPending || !anyRunning}
              onClick={() => sortMutation.mutate()}
            >
              {sortMutation.isPending ? 'Przypisywanie…' : 'Przypisz do strefy'}
            </Button>
          </CardContent>
        </Card>

        <Card className="xl:col-span-2">
          <CardHeader>
            <CardTitle>Ostatnie zdarzenia</CardTitle>
            <CardDescription>Historia istotnych zmian w operacjach (audit).</CardDescription>
          </CardHeader>
          <CardContent>
            {auditQuery.isLoading ? <FeedListSkeleton rows={4} className="rounded-xl border" /> : null}
            <ul className="grid gap-2 text-sm">
              {(auditQuery.data?.items ?? []).map((entry) => (
                <li key={entry.id} className="border-border rounded-xl border px-3 py-2">
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <span className="font-medium">
                      {entry.entityType === 'ExceptionCase' ? 'Incydent' : entry.entityType}
                      {' · '}
                      {statusLabel(entry.action)}
                    </span>
                    <span className="text-muted-foreground text-xs">
                      {new Date(entry.occurredAtUtc).toLocaleString('pl-PL')}
                    </span>
                  </div>
                  <p className="text-muted-foreground">{entry.summary}</p>
                  {entry.entityType === 'Package' && entry.entityId ? (
                    <p className="mt-1 text-xs">
                      <EntityLink kind="packages" id={entry.entityId}>
                        Otwórz paczkę
                      </EntityLink>
                    </p>
                  ) : null}
                  {entry.entityType === 'Order' && entry.entityId ? (
                    <p className="mt-1 text-xs">
                      <EntityLink kind="orders" id={entry.entityId}>
                        Otwórz zamówienie
                      </EntityLink>
                    </p>
                  ) : null}
                </li>
              ))}
              {!auditQuery.isLoading && (auditQuery.data?.items.length ?? 0) === 0 ? (
                <p className="text-muted-foreground">
                  Brak wpisów — utwórz zamówienie lub przypisz paczkę.
                </p>
              ) : null}
            </ul>
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
