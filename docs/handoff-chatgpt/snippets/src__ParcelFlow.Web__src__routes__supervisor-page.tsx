import { Link } from '@tanstack/react-router'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import {
  AlertTriangle,
  ArrowRight,
  ClipboardList,
  Package,
  PackageCheck,
  Truck,
  Workflow,
} from 'lucide-react'
import { toast } from 'sonner'
import { EntityLink } from '@/components/EntityLink'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from '@/components/ui/alert-dialog'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { FeedListSkeleton, TableListSkeleton } from '@/components/skeletons'
import { fetchConveyorLines } from '@/features/conveyors/api'
import {
  fetchExceptionCases,
  resolveExceptionCase,
} from '@/features/exceptions/api'
import { fetchOrders } from '@/features/orders/api'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { fetchPackageLookups } from '@/features/shipments/api'
import { fetchShipments } from '@/features/shipments/api'
import { isApiProblemError } from '@/lib/api/errors'
import { formatDateTime } from '@/lib/format'
import { cn } from '@/lib/utils'

/** Desktop-oriented shift board — queues + open incidents, not a KPI farm. */
export function SupervisorPage() {
  const queryClient = useQueryClient()
  const { hasPermission } = useSession()
  const canResolve = hasPermission(Permissions.IncidentsResolve)
  const canSortation = hasPermission(Permissions.SortationRead)
  const canShipments = hasPermission(Permissions.ShipmentsRead)
  const canPack = hasPermission(Permissions.PackagesPack)
  const canOrders = hasPermission(Permissions.OrdersRead)

  const packingQueueQuery = useQuery({
    queryKey: ['orders', 'supervisor-packing'],
    queryFn: async () => {
      const [received, packing] = await Promise.all([
        fetchOrders({
          status: 'Received',
          page: 1,
          pageSize: 15,
          sortBy: 'orderedAtUtc',
          sortDir: 'asc',
        }),
        fetchOrders({
          status: 'Packing',
          page: 1,
          pageSize: 15,
          sortBy: 'orderedAtUtc',
          sortDir: 'asc',
        }),
      ])
      const map = new Map(received.items.map((o) => [o.id, o]))
      for (const o of packing.items) map.set(o.id, o)
      return [...map.values()]
    },
    enabled: canOrders,
    refetchInterval: 30_000,
  })

  const shipQueueQuery = useQuery({
    queryKey: ['lookups', 'packages', 'supervisor-ship'],
    queryFn: fetchPackageLookups,
    enabled: hasPermission(Permissions.PackagesRead),
    refetchInterval: 30_000,
  })

  const openIncidentsQuery = useQuery({
    queryKey: ['exceptions', 'supervisor-open'],
    queryFn: () =>
      fetchExceptionCases({
        status: 'Open',
        page: 1,
        pageSize: 20,
        sortBy: 'openedAtUtc',
        sortDir: 'desc',
      }),
    enabled: hasPermission(Permissions.IncidentsRead),
    refetchInterval: 20_000,
  })

  const recentShipmentsQuery = useQuery({
    queryKey: ['shipments', 'supervisor-recent'],
    queryFn: () =>
      fetchShipments({ page: 1, pageSize: 8, sortBy: 'trackingNumber', sortDir: 'desc' }),
    enabled: canShipments,
    refetchInterval: 30_000,
  })

  const conveyorsQuery = useQuery({
    queryKey: ['conveyors', 'supervisor'],
    queryFn: fetchConveyorLines,
    enabled: canSortation,
    refetchInterval: 30_000,
  })

  const resolveMutation = useMutation({
    mutationFn: resolveExceptionCase,
    onSuccess: async (resolved) => {
      toast.success(`Zamknięto ${resolved.caseNumber}`)
      await queryClient.invalidateQueries({ queryKey: ['exceptions'] })
    },
    onError: (error) => {
      toast.error(isApiProblemError(error) ? (error.problem.detail ?? error.message) : 'Błąd')
    },
  })

  const packingQueue = packingQueueQuery.data ?? []
  const shipQueue = (shipQueueQuery.data ?? []).filter((p) => !p.hasActiveShipment)
  const openIncidents = openIncidentsQuery.data?.items ?? []
  const faultedLines = (conveyorsQuery.data ?? []).filter((l) => l.status === 'Faulted')

  return (
    <div className="mx-auto grid w-full max-w-[1400px] gap-5">
      <PageHeader
        title="Nadzór zmiany"
        description="Kolejki pracy i incydenty wymagające decyzji — bez zbędnych KPI."
        actions={
          <div className="flex flex-wrap gap-2">
            <Button asChild variant="outline" size="sm" className="gap-2">
              <Link to="/reports">
                <ClipboardList className="size-4" />
                Raporty
              </Link>
            </Button>
            <Button asChild variant="outline" size="sm" className="gap-2">
              <Link to="/exceptions">
                <AlertTriangle className="size-4" />
                Incydenty
              </Link>
            </Button>
          </div>
        }
      />

      {faultedLines.length > 0 ? (
        <Alert variant="destructive">
          <AlertTriangle />
          <AlertTitle>Linie w awarii (symulator)</AlertTitle>
          <AlertDescription>
            {faultedLines.map((l) => l.name).join(', ')} — sprawdź sortownię.
            {canSortation ? (
              <>
                {' '}
                <Link to="/work/sorting" className="underline">
                  Workspace sortowni
                </Link>
              </>
            ) : null}
          </AlertDescription>
        </Alert>
      ) : null}

      <div className="grid gap-4 lg:grid-cols-[minmax(0,1.1fr)_minmax(0,1fr)]">
        <Card className="gap-0 py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <div className="flex items-center justify-between gap-2">
              <div>
                <CardTitle className="flex items-center gap-2">
                  <AlertTriangle className="text-destructive size-4" />
                  Wymaga działania
                </CardTitle>
                <CardDescription>Otwarte incydenty</CardDescription>
              </div>
              <span className="tabular-nums text-sm font-semibold">{openIncidents.length}</span>
            </div>
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {openIncidentsQuery.isLoading ? <FeedListSkeleton rows={4} /> : null}
            {!openIncidentsQuery.isLoading && openIncidents.length === 0 ? (
              <p className="text-muted-foreground px-4 py-4 text-sm">Brak otwartych incydentów.</p>
            ) : null}
            <ul className="divide-border divide-y">
              {openIncidents.map((item) => (
                <li key={item.id} className="flex flex-wrap items-start justify-between gap-3 px-4 py-3">
                  <div className="min-w-0 space-y-1">
                    <p className="font-medium tabular-nums">{item.caseNumber}</p>
                    <p className="text-muted-foreground line-clamp-2 text-sm">{item.reason}</p>
                    <p className="text-muted-foreground text-xs">
                      {formatDateTime(item.openedAtUtc)}
                      {item.packageNumber ? ` · ${item.packageNumber}` : ''}
                    </p>
                    {item.packageId ? (
                      <EntityLink kind="packages" id={item.packageId} className="text-xs">
                        Paczka
                      </EntityLink>
                    ) : null}
                  </div>
                  <div className="flex shrink-0 flex-wrap gap-2">
                    <Button asChild variant="outline" size="sm">
                      <Link to="/exceptions" hash={item.id}>
                        Szczegóły
                      </Link>
                    </Button>
                    {canResolve ? (
                      <AlertDialog>
                        <AlertDialogTrigger asChild>
                          <Button
                            type="button"
                            size="sm"
                            disabled={resolveMutation.isPending}
                          >
                            Zamknij
                          </Button>
                        </AlertDialogTrigger>
                        <AlertDialogContent>
                          <AlertDialogHeader>
                            <AlertDialogTitle>Zamknąć incydent {item.caseNumber}?</AlertDialogTitle>
                            <AlertDialogDescription>
                              Potwierdź rozwiązanie — akcja jest widoczna w audycie.
                            </AlertDialogDescription>
                          </AlertDialogHeader>
                          <AlertDialogFooter>
                            <AlertDialogCancel>Anuluj</AlertDialogCancel>
                            <AlertDialogAction
                              onClick={() => resolveMutation.mutate(item.id)}
                            >
                              Zamknij incydent
                            </AlertDialogAction>
                          </AlertDialogFooter>
                        </AlertDialogContent>
                      </AlertDialog>
                    ) : null}
                  </div>
                </li>
              ))}
            </ul>
          </CardContent>
        </Card>

        <div className="grid gap-4">
          <Card className="gap-0 py-0">
            <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
              <div className="flex items-center justify-between gap-2">
                <div>
                  <CardTitle className="flex items-center gap-2">
                    <PackageCheck className="size-4" />
                    Pakowanie
                  </CardTitle>
                  <CardDescription>Przyjęte / w pakowaniu</CardDescription>
                </div>
                <div className="flex items-center gap-2">
                  <span className="tabular-nums text-sm font-semibold">{packingQueue.length}</span>
                  {canPack ? (
                    <Button asChild variant="ghost" size="sm" className="gap-1">
                      <Link to="/work/packing">
                        Workspace
                        <ArrowRight className="size-3.5" />
                      </Link>
                    </Button>
                  ) : null}
                </div>
              </div>
            </CardHeader>
            <CardContent className="max-h-56 overflow-y-auto px-0 pt-0">
              {packingQueueQuery.isLoading ? <TableListSkeleton columns={2} rows={4} /> : null}
              <ul className="divide-border divide-y">
                {packingQueue.map((order) => (
                  <li key={order.id} className="flex items-center justify-between gap-2 px-4 py-2.5 text-sm">
                    <div className="min-w-0">
                      <EntityLink kind="orders" id={order.id} className="font-medium tabular-nums">
                        {order.orderNumber}
                      </EntityLink>
                      <p className="text-muted-foreground truncate text-xs">{order.customerName}</p>
                    </div>
                    <StatusBadge status={order.status} />
                  </li>
                ))}
                {!packingQueueQuery.isLoading && packingQueue.length === 0 ? (
                  <li className="text-muted-foreground px-4 py-3 text-sm">Kolejka pusta.</li>
                ) : null}
              </ul>
            </CardContent>
          </Card>

          <Card className="gap-0 py-0">
            <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
              <div className="flex items-center justify-between gap-2">
                <div>
                  <CardTitle className="flex items-center gap-2">
                    <Truck className="size-4" />
                    Do wysyłki
                  </CardTitle>
                  <CardDescription>Paczki bez aktywnej wysyłki</CardDescription>
                </div>
                <div className="flex items-center gap-2">
                  <span className="tabular-nums text-sm font-semibold">{shipQueue.length}</span>
                  {canShipments ? (
                    <Button asChild variant="ghost" size="sm" className="gap-1">
                      <Link to="/work/shipping">
                        Workspace
                        <ArrowRight className="size-3.5" />
                      </Link>
                    </Button>
                  ) : null}
                </div>
              </div>
            </CardHeader>
            <CardContent className="max-h-48 overflow-y-auto px-0 pt-0">
              <ul className="divide-border divide-y">
                {shipQueue.slice(0, 12).map((pkg) => (
                  <li key={pkg.id} className="flex items-center justify-between gap-2 px-4 py-2.5 text-sm">
                    <EntityLink kind="packages" id={pkg.id} className="font-medium tabular-nums">
                      {pkg.packageNumber}
                    </EntityLink>
                    <span className="text-muted-foreground truncate text-xs">{pkg.orderNumber}</span>
                  </li>
                ))}
                {!shipQueueQuery.isLoading && shipQueue.length === 0 ? (
                  <li className="text-muted-foreground px-4 py-3 text-sm">Brak paczek oczekujących.</li>
                ) : null}
              </ul>
            </CardContent>
          </Card>
        </div>
      </div>

      <div className="grid gap-4 md:grid-cols-2">
        {canShipments ? (
          <Card className="gap-0 py-0">
            <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
              <CardTitle className="flex items-center gap-2 text-base">
                <Package className="size-4" />
                Ostatnie wysyłki
              </CardTitle>
            </CardHeader>
            <CardContent className="px-0 pt-0">
              <ul className="divide-border divide-y">
                {(recentShipmentsQuery.data?.items ?? []).map((s) => (
                  <li key={s.id} className="flex items-center justify-between gap-2 px-4 py-2.5 text-sm">
                    <div>
                      <p className="font-medium tabular-nums">{s.trackingNumber}</p>
                      <p className="text-muted-foreground text-xs">{s.packageNumber}</p>
                    </div>
                    <StatusBadge status={s.status} />
                  </li>
                ))}
              </ul>
            </CardContent>
          </Card>
        ) : null}

        {canSortation ? (
          <Card className="gap-0 py-0">
            <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
              <div className="flex items-center justify-between">
                <CardTitle className="flex items-center gap-2 text-base">
                  <Workflow className="size-4" />
                  Linie sortujące
                </CardTitle>
                <Button asChild variant="ghost" size="sm">
                  <Link to="/work/sorting">Workspace</Link>
                </Button>
              </div>
              <CardDescription>Status symulatora — nie PLC</CardDescription>
            </CardHeader>
            <CardContent className="grid gap-2 px-4 py-3">
              {(conveyorsQuery.data ?? []).map((line) => (
                <div
                  key={line.id}
                  className={cn(
                    'flex items-center justify-between gap-2 rounded-lg border px-3 py-2 text-sm',
                    line.status === 'Faulted' && 'border-destructive/40',
                  )}
                >
                  <span>{line.name}</span>
                  <StatusBadge status={line.status} />
                </div>
              ))}
            </CardContent>
          </Card>
        ) : null}
      </div>
    </div>
  )
}
