import { useMemo, useState } from 'react'
import { Link } from '@tanstack/react-router'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { LayoutGrid, MoreHorizontal } from 'lucide-react'
import { toast } from 'sonner'
import { EntityLink } from '@/components/EntityLink'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { Label } from '@/components/ui/label'
import { Separator } from '@/components/ui/separator'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import { FeedListSkeleton, TableListSkeleton } from '@/components/skeletons'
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
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { fetchPackageLookups, fetchSortingZoneLookups } from '@/features/shipments/api'
import { isApiProblemError } from '@/lib/api/errors'
import { statusLabel } from '@/lib/status'
import { cn } from '@/lib/utils'
import { canSortPackage } from '@/lib/workflow'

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
      return { label: 'Offline', className: 'bg-muted text-muted-foreground' }
  }
}

export function ConveyorsPage() {
  const queryClient = useQueryClient()
  const { hasPermission } = useSession()
  const canReadAudit = hasPermission(Permissions.SystemRead)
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
      toast.error(isApiProblemError(error) ? (error.problem.detail ?? error.message) : 'Błąd')
    },
  })

  const sortMutation = useMutation({
    mutationFn: () => simulateSort(packageId, zoneId),
    meta: { suppressGlobalError: true },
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
      (packagesQuery.data ?? [])
        .filter((p) => canSortPackage(p.status))
        .map((p) => ({
          value: p.id,
          label: `${p.packageNumber} - ${p.orderNumber}`,
        })),
    [packagesQuery.data],
  )
  const zoneOptions = useMemo(
    () =>
      (zonesQuery.data ?? []).map((z) => ({
        value: z.id,
        label: `${z.code} - ${z.name}`,
      })),
    [zonesQuery.data],
  )

  const lines = linesQuery.data ?? []
  const runningCount = lines.filter((l) => l.status === 'Running').length
  const faultedCount = lines.filter((l) => l.status === 'Faulted').length
  const anyRunning = runningCount > 0

  return (
    <div className="grid gap-6">
      <PageHeader
        title="Sortownia"
        description="Symulator - bez integracji PLC."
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
            {hubState === 'reconnecting'
              ? 'Połączenie odświeżające jest niestabilne'
              : 'Brak połączenia na żywo'}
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

      <section className="grid gap-2">
        <div className="flex flex-wrap items-baseline justify-between gap-2">
          <h2 className="text-sm font-medium">Linie</h2>
          {linesQuery.isSuccess ? (
            <p className="text-muted-foreground text-xs tabular-nums">
              {lines.length} łącznie · {runningCount} w pracy · {faultedCount} awaria
            </p>
          ) : null}
        </div>
        <Separator />
        {linesQuery.isLoading ? <TableListSkeleton columns={4} rows={3} /> : null}
        {linesQuery.isError ? (
          <Alert variant="destructive">
            <AlertTitle>Nie udało się pobrać linii</AlertTitle>
            <AlertDescription className="flex flex-wrap items-center gap-2">
              {linesQuery.error instanceof Error ? linesQuery.error.message : 'Nieznany błąd'}
              <Button type="button" size="sm" variant="outline" onClick={() => void linesQuery.refetch()}>
                Ponów
              </Button>
            </AlertDescription>
          </Alert>
        ) : null}
        {linesQuery.isSuccess && lines.length === 0 ? (
          <p className="text-muted-foreground py-3 text-sm">Brak linii.</p>
        ) : null}
        {linesQuery.isSuccess && lines.length > 0 ? (
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Nazwa</TableHead>
                <TableHead>Kod</TableHead>
                <TableHead>Strefy</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="w-12" />
              </TableRow>
            </TableHeader>
            <TableBody>
              {lines.map((line) => (
                <TableRow key={line.id}>
                  <TableCell className="font-medium">{line.name}</TableCell>
                  <TableCell className="tabular-nums">{line.code}</TableCell>
                  <TableCell className="tabular-nums">{line.zoneCount}</TableCell>
                  <TableCell>
                    <StatusBadge status={line.status} />
                  </TableCell>
                  <TableCell>
                    <DropdownMenu>
                      <DropdownMenuTrigger asChild>
                        <Button
                          type="button"
                          variant="ghost"
                          size="icon-sm"
                          disabled={statusMutation.isPending}
                          aria-label={`Status ${line.name}`}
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
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        ) : null}
      </section>

      <section className="grid max-w-lg gap-3">
        <h2 className="text-sm font-medium">Przypisz do strefy (symulacja)</h2>
        <Separator />
        {!anyRunning && linesQuery.isSuccess ? (
          <Alert>
            <AlertTitle>Brak linii w pracy</AlertTitle>
            <AlertDescription>
              Ustaw status „Praca” na linii, zanim przypiszesz paczkę.
            </AlertDescription>
          </Alert>
        ) : null}
        {packagesQuery.isError ? (
          <Alert variant="destructive">
            <AlertTitle>Nie udało się pobrać paczek</AlertTitle>
          </Alert>
        ) : null}
        {zonesQuery.isError ? (
          <Alert variant="destructive">
            <AlertTitle>Nie udało się pobrać stref</AlertTitle>
          </Alert>
        ) : null}
        <div className="grid gap-2">
          <Label htmlFor="conveyor-package">Paczka</Label>
          <LookupCombobox
            id="conveyor-package"
            value={packageId}
            onChange={setPackageId}
            options={packageOptions}
            placeholder="Wybierz paczkę…"
          />
        </div>
        <div className="grid gap-2">
          <Label htmlFor="conveyor-zone">Strefa</Label>
          <LookupCombobox
            id="conveyor-zone"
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
      </section>

      {canReadAudit ? (
      <section className="grid gap-2">
        <h2 className="text-sm font-medium">Ostatnie zdarzenia</h2>
        <Separator />
        {auditQuery.isLoading ? <FeedListSkeleton rows={4} /> : null}
        {auditQuery.isError ? (
          <Alert variant="destructive">
            <AlertTitle>Nie udało się pobrać audytu</AlertTitle>
          </Alert>
        ) : null}
        {auditQuery.isSuccess && (auditQuery.data?.items.length ?? 0) === 0 ? (
          <p className="text-muted-foreground text-sm">Brak wpisów.</p>
        ) : null}
        {auditQuery.isSuccess ? (
          <ul className="divide-border divide-y text-sm">
            {(auditQuery.data?.items ?? []).map((entry) => (
              <li key={entry.id} className="py-2.5">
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
      </section>
      ) : null}
    </div>
  )
}
