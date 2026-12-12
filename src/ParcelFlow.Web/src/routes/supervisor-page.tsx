import { Link } from '@tanstack/react-router'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { AlertTriangle, ArrowRight, FlaskConical } from 'lucide-react'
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
import { Separator } from '@/components/ui/separator'
import { FeedListSkeleton } from '@/components/skeletons'
import { fetchConveyorLines } from '@/features/conveyors/api'
import { fetchExceptionCases, resolveExceptionCase } from '@/features/exceptions/api'
import { fetchOrders } from '@/features/orders/api'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { fetchPackageLookups, fetchShipments } from '@/features/shipments/api'
import { isApiProblemError } from '@/lib/api/errors'
import { formatDateTime } from '@/lib/format'
import type { UseQueryResult } from '@tanstack/react-query'
import type { ReactNode } from 'react'

function QueryBlock({
  label,
  query,
  enabled,
  children,
}: {
  label: string
  query: UseQueryResult<unknown>
  enabled: boolean
  children: (args: { empty: boolean }) => ReactNode
}) {
  if (!enabled) {
    return (
      <p className="text-muted-foreground text-xs">
        Brak uprawnień do sekcji „{label}”.
      </p>
    )
  }
  if (query.isLoading) return <FeedListSkeleton rows={3} />
  if (query.isError) {
    return (
      <Alert variant="destructive">
        <AlertTitle>Błąd: {label}</AlertTitle>
        <AlertDescription className="flex flex-wrap items-center gap-2">
          {isApiProblemError(query.error)
            ? (query.error.problem.detail ?? query.error.message)
            : query.error instanceof Error
              ? query.error.message
              : 'Nieznany błąd.'}
          <Button type="button" size="sm" variant="outline" onClick={() => void query.refetch()}>
            Ponów
          </Button>
        </AlertDescription>
      </Alert>
    )
  }
  return <>{children({ empty: false })}</>
}

export function SupervisorPage() {
  const queryClient = useQueryClient()
  const { hasPermission } = useSession()
  const canResolve = hasPermission(Permissions.IncidentsResolve)
  const canSortation = hasPermission(Permissions.SortationRead)
  const canShipments = hasPermission(Permissions.ShipmentsRead)
  const canSimulate = hasPermission(Permissions.ShipmentsSimulate)
  const canPack = hasPermission(Permissions.PackagesPack)
  const canOrders = hasPermission(Permissions.OrdersRead)
  const canPackages = hasPermission(Permissions.PackagesRead)
  const canIncidents = hasPermission(Permissions.IncidentsRead)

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
    enabled: canPackages,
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
    enabled: canIncidents,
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
    meta: { suppressGlobalError: true },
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
    <div className="mx-auto grid w-full max-w-[1200px] gap-6">
      <PageHeader
        title="Nadzór"
        actions={
          <div className="flex flex-wrap gap-2">
            {canSimulate ? (
              <Button asChild variant="outline" size="sm" className="gap-2">
                <Link to="/work/shipping-simulator">
                  <FlaskConical className="size-4" />
                  Symulator wysyłek
                </Link>
              </Button>
            ) : null}
            <Button asChild variant="outline" size="sm">
              <Link to="/reports">Raporty</Link>
            </Button>
            <Button asChild variant="outline" size="sm">
              <Link to="/exceptions">Incydenty</Link>
            </Button>
          </div>
        }
      />

      {canSortation && conveyorsQuery.isSuccess && faultedLines.length > 0 ? (
        <Alert variant="destructive">
          <AlertTriangle />
          <AlertTitle>Linie w awarii (symulator)</AlertTitle>
          <AlertDescription>
            {faultedLines.map((l) => l.name).join(', ')}
            {canSortation ? (
              <>
                {' '}
                <Link to="/work/sorting" className="underline">
                  Sortownia
                </Link>
              </>
            ) : null}
          </AlertDescription>
        </Alert>
      ) : null}

      <section className="grid gap-2">
        <div className="flex items-baseline justify-between gap-2">
          <h2 className="text-sm font-medium">Otwarte incydenty</h2>
          {openIncidentsQuery.isSuccess ? (
            <span className="text-muted-foreground text-xs tabular-nums">
              {openIncidents.length}
            </span>
          ) : null}
        </div>
        <Separator />
        <QueryBlock label="incydenty" query={openIncidentsQuery} enabled={canIncidents}>
          {() =>
            openIncidents.length === 0 ? (
              <p className="text-muted-foreground py-3 text-sm">Brak otwartych incydentów.</p>
            ) : (
              <ul className="divide-border divide-y">
                {openIncidents.map((item) => (
                  <li
                    key={item.id}
                    className="flex flex-wrap items-start justify-between gap-3 py-3"
                  >
                    <div className="min-w-0 space-y-0.5">
                      <p className="text-sm font-medium tabular-nums">{item.caseNumber}</p>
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
                            <Button type="button" size="sm" disabled={resolveMutation.isPending}>
                              Zamknij
                            </Button>
                          </AlertDialogTrigger>
                          <AlertDialogContent>
                            <AlertDialogHeader>
                              <AlertDialogTitle>
                                Zamknąć incydent {item.caseNumber}?
                              </AlertDialogTitle>
                              <AlertDialogDescription>
                                Potwierdź rozwiązanie - wpis trafi do audytu.
                              </AlertDialogDescription>
                            </AlertDialogHeader>
                            <AlertDialogFooter>
                              <AlertDialogCancel>Anuluj</AlertDialogCancel>
                              <AlertDialogAction onClick={() => resolveMutation.mutate(item.id)}>
                                Zamknij
                              </AlertDialogAction>
                            </AlertDialogFooter>
                          </AlertDialogContent>
                        </AlertDialog>
                      ) : null}
                    </div>
                  </li>
                ))}
              </ul>
            )
          }
        </QueryBlock>
      </section>

      <div className="grid gap-6 md:grid-cols-2">
        <section className="grid gap-2">
          <div className="flex items-baseline justify-between gap-2">
            <h2 className="text-sm font-medium">Pakowanie</h2>
            <div className="flex items-center gap-2">
              {packingQueueQuery.isSuccess ? (
                <span className="text-muted-foreground text-xs tabular-nums">
                  {packingQueue.length}
                </span>
              ) : null}
              {canPack ? (
                <Button asChild variant="ghost" size="sm" className="h-7 gap-1 px-2">
                  <Link to="/work/packing">
                    Workspace
                    <ArrowRight className="size-3.5" />
                  </Link>
                </Button>
              ) : null}
            </div>
          </div>
          <Separator />
          <QueryBlock label="pakowanie" query={packingQueueQuery} enabled={canOrders}>
            {() =>
              packingQueue.length === 0 ? (
                <p className="text-muted-foreground py-3 text-sm">Kolejka pusta.</p>
              ) : (
                <ul className="divide-border max-h-56 divide-y overflow-y-auto">
                  {packingQueue.map((order) => (
                    <li
                      key={order.id}
                      className="flex items-center justify-between gap-2 py-2 text-sm"
                    >
                      <div className="min-w-0">
                        <EntityLink
                          kind="orders"
                          id={order.id}
                          className="font-medium tabular-nums"
                        >
                          {order.orderNumber}
                        </EntityLink>
                        <p className="text-muted-foreground truncate text-xs">
                          {order.customerName}
                        </p>
                      </div>
                      <StatusBadge status={order.status} />
                    </li>
                  ))}
                </ul>
              )
            }
          </QueryBlock>
        </section>

        <section className="grid gap-2">
          <div className="flex items-baseline justify-between gap-2">
            <h2 className="text-sm font-medium">Do wysyłki</h2>
            <div className="flex items-center gap-2">
              {shipQueueQuery.isSuccess ? (
                <span className="text-muted-foreground text-xs tabular-nums">{shipQueue.length}</span>
              ) : null}
              {canShipments ? (
                <Button asChild variant="ghost" size="sm" className="h-7 gap-1 px-2">
                  <Link to="/work/shipping">
                    Workspace
                    <ArrowRight className="size-3.5" />
                  </Link>
                </Button>
              ) : null}
            </div>
          </div>
          <Separator />
          <QueryBlock label="wysyłki (paczki)" query={shipQueueQuery} enabled={canPackages}>
            {() =>
              shipQueue.length === 0 ? (
                <p className="text-muted-foreground py-3 text-sm">Brak paczek oczekujących.</p>
              ) : (
                <ul className="divide-border max-h-56 divide-y overflow-y-auto">
                  {shipQueue.slice(0, 12).map((pkg) => (
                    <li
                      key={pkg.id}
                      className="flex items-center justify-between gap-2 py-2 text-sm"
                    >
                      <EntityLink
                        kind="packages"
                        id={pkg.id}
                        className="font-medium tabular-nums"
                      >
                        {pkg.packageNumber}
                      </EntityLink>
                      <span className="text-muted-foreground truncate text-xs">
                        {pkg.orderNumber}
                      </span>
                    </li>
                  ))}
                </ul>
              )
            }
          </QueryBlock>
        </section>
      </div>

      <div className="grid gap-6 md:grid-cols-2">
        {canShipments ? (
          <section className="grid gap-2">
            <h2 className="text-sm font-medium">Ostatnie wysyłki</h2>
            <Separator />
            <QueryBlock label="wysyłki" query={recentShipmentsQuery} enabled={canShipments}>
              {() => {
                const items = recentShipmentsQuery.data?.items ?? []
                return items.length === 0 ? (
                  <p className="text-muted-foreground py-3 text-sm">Brak wysyłek.</p>
                ) : (
                  <ul className="divide-border divide-y">
                    {items.map((s) => (
                      <li
                        key={s.id}
                        className="flex items-center justify-between gap-2 py-2 text-sm"
                      >
                        <div>
                          <p className="font-medium tabular-nums">{s.trackingNumber}</p>
                          <p className="text-muted-foreground text-xs">{s.packageNumber}</p>
                        </div>
                        <StatusBadge status={s.status} />
                      </li>
                    ))}
                  </ul>
                )
              }}
            </QueryBlock>
          </section>
        ) : null}

        {canSortation ? (
          <section className="grid gap-2">
            <div className="flex items-baseline justify-between gap-2">
              <h2 className="text-sm font-medium">Linie (symulator)</h2>
              <Button asChild variant="ghost" size="sm" className="h-7 px-2">
                <Link to="/work/sorting">Workspace</Link>
              </Button>
            </div>
            <Separator />
            <QueryBlock label="linie" query={conveyorsQuery} enabled={canSortation}>
              {() => (
                <ul className="divide-border divide-y">
                  {(conveyorsQuery.data ?? []).map((line) => (
                    <li
                      key={line.id}
                      className="flex items-center justify-between gap-2 py-2 text-sm"
                    >
                      <span>{line.name}</span>
                      <StatusBadge status={line.status} />
                    </li>
                  ))}
                </ul>
              )}
            </QueryBlock>
          </section>
        ) : null}
      </div>
    </div>
  )
}
