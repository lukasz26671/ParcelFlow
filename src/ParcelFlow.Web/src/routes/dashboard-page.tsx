import { useMemo } from 'react'
import { Link } from '@tanstack/react-router'
import { useQuery } from '@tanstack/react-query'
import {
  AlertTriangle,
  ArrowRight,
  Boxes,
  CheckCircle2,
  ClipboardList,
  Package,
  Siren,
  Truck,
  Users,
} from 'lucide-react'
import {
  Area,
  AreaChart,
  CartesianGrid,
  Cell,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import { EntityLink } from '@/components/EntityLink'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardAction, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Progress } from '@/components/ui/progress'
import { Skeleton } from '@/components/ui/skeleton'
import { BlockCardsSkeleton, ChartSkeleton, FeedListSkeleton } from '@/components/skeletons'
import { fetchDashboardSummary } from '@/features/dashboard/api'
import {
  fetchConveyorReport,
  fetchExceptionSlaReport,
  fetchFulfillmentReport,
  fetchPackingStationReport,
} from '@/features/reports/api'
import { ReportChartTooltip } from '@/features/reports/report-chart-tooltip'
import { ReportKpiCard } from '@/features/reports/report-kpi-card'
import { defaultReportRange, formatPlDate } from '@/features/reports/range'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { isApiProblemError } from '@/lib/api/errors'
import { formatDateTime, formatMoney, formatNumber } from '@/lib/format'
import { queryKeys } from '@/lib/query-keys'

const RANGE_DAYS = 14

const QUICK_ACTIONS = [
  { to: '/orders', label: 'Zamówienia', icon: ClipboardList, permission: Permissions.OrdersRead },
  { to: '/packing', label: 'Pakowanie', icon: Package, permission: Permissions.PackagesPack },
  { to: '/shipments', label: 'Wysyłki', icon: Truck, permission: Permissions.ShipmentsRead },
  { to: '/exceptions', label: 'Incydenty', icon: Siren, permission: Permissions.IncidentsRead },
  { to: '/customers', label: 'Klienci', icon: Users, permission: Permissions.OrdersRead },
  { to: '/products', label: 'Produkty', icon: Boxes, permission: Permissions.OrdersRead },
] as const

function greeting() {
  const hour = new Date().getHours()
  if (hour < 6) return 'Dobrej nocy'
  if (hour < 12) return 'Dzień dobry'
  if (hour < 18) return 'Miłego popołudnia'
  return 'Dobry wieczór'
}

export function DashboardPage() {
  const { session, hasPermission } = useSession()
  const canCreateOrder = hasPermission(Permissions.OrdersCreate)
  const canPack = hasPermission(Permissions.PackagesPack)
  const canReports = hasPermission(Permissions.ReportsRead)

  const range = useMemo(() => defaultReportRange(RANGE_DAYS), [])
  const { from, to } = range

  const summaryQuery = useQuery({
    queryKey: ['dashboard', 'summary'],
    queryFn: fetchDashboardSummary,
    refetchInterval: 60_000,
  })
  const fulfillmentQuery = useQuery({
    queryKey: queryKeys.reports.fulfillment(from, to),
    queryFn: () => fetchFulfillmentReport(from, to),
    enabled: canReports,
    staleTime: 60_000,
  })
  const exceptionsQuery = useQuery({
    queryKey: queryKeys.reports.exceptionsSla(from, to),
    queryFn: () => fetchExceptionSlaReport(from, to),
    enabled: canReports,
    staleTime: 60_000,
  })
  const conveyorQuery = useQuery({
    queryKey: queryKeys.reports.conveyor(from, to),
    queryFn: () => fetchConveyorReport(from, to),
    enabled: canReports,
    staleTime: 60_000,
  })
  const packingQuery = useQuery({
    queryKey: queryKeys.reports.packing(from, to),
    queryFn: () => fetchPackingStationReport(from, to),
    enabled: canReports,
    staleTime: 60_000,
  })

  const summary = summaryQuery.data
  const fulfillment = fulfillmentQuery.data
  const exceptions = exceptionsQuery.data
  const conveyor = conveyorQuery.data
  const packing = packingQuery.data

  const chartData = useMemo(
    () =>
      fulfillment?.throughputByDay.map((d) => ({
        day: formatPlDate(d.day),
        orders: d.ordersReceived,
        packages: d.packagesPacked,
      })) ?? [],
    [fulfillment?.throughputByDay],
  )
  const totalOrders = chartData.reduce((sum, d) => sum + d.orders, 0)
  const totalPackages = chartData.reduce((sum, d) => sum + d.packages, 0)
  const hasTraffic = chartData.some((d) => d.orders > 0 || d.packages > 0)

  const completed = fulfillment?.ordersCompleted ?? 0
  const received = fulfillment?.ordersReceived ?? 0
  const completionPct = received > 0 ? (completed / received) * 100 : null
  const openExceptions = (exceptions?.openCount ?? 0) + (exceptions?.inProgressCount ?? 0)
  const totalExceptions = openExceptions + (exceptions?.resolvedCount ?? 0)
  const resolvedPct =
    exceptions && totalExceptions > 0 ? (exceptions.resolvedCount / totalExceptions) * 100 : 0

  const orderMix = [
    { name: 'Ukończone', value: completed, color: 'var(--color-chart-3)' },
    { name: 'W toku', value: Math.max(0, received - completed), color: 'var(--color-chart-2)' },
  ].filter((row) => row.value > 0)

  const topStations = [...(packing?.stations ?? [])]
    .sort((a, b) => b.packageCount - a.packageCount)
    .slice(0, 4)
  const maxStation = Math.max(1, ...topStations.map((s) => s.packageCount))

  const visibleActions = QUICK_ACTIONS.filter((a) => hasPermission(a.permission))
  const name = session?.displayName?.split(' ')[0]

  return (
    <div className="flex min-h-0 flex-1 flex-col gap-4">
      <PageHeader
        title={name ? `${greeting()}, ${name}` : 'Pulpit'}
        description={
          summaryQuery.isSuccess
            ? `${summary!.pendingOrderCount} zamówień w toku · ${formatMoney(summary!.orderValueTotal)} łącznie`
            : 'Podsumowanie pracy hali i zamówień'
        }
        actions={
          <div className="flex flex-wrap gap-2">
            {canCreateOrder ? (
              <Button asChild size="sm">
                <Link to="/orders">
                  Nowe zamówienie
                  <ArrowRight className="size-4" />
                </Link>
              </Button>
            ) : null}
            {canPack ? (
              <Button asChild variant="outline" size="sm">
                <Link to="/packing">Pakowanie</Link>
              </Button>
            ) : null}
          </div>
        }
      />

      {summaryQuery.isError ? (
        <Alert variant="destructive">
          <AlertTriangle />
          <AlertTitle>Nie udało się pobrać pulpitu</AlertTitle>
          <AlertDescription className="flex flex-wrap items-center gap-3">
            {isApiProblemError(summaryQuery.error)
              ? (summaryQuery.error.problem.detail ?? summaryQuery.error.message)
              : summaryQuery.error instanceof Error
                ? summaryQuery.error.message
                : 'Nieznany błąd.'}
            <Button type="button" size="sm" variant="outline" onClick={() => void summaryQuery.refetch()}>
              Ponów
            </Button>
          </AlertDescription>
        </Alert>
      ) : null}

      <section className="grid gap-3 sm:grid-cols-2 xl:grid-cols-6">
        <ReportKpiCard
          label="Zamówienia"
          loading={summaryQuery.isLoading}
          value={summary ? formatNumber(summary.orderCount) : '-'}
          hint={summary ? `${formatNumber(summary.pendingOrderCount)} w toku` : undefined}
        />
        <ReportKpiCard
          label="Wartość"
          loading={summaryQuery.isLoading}
          value={summary ? formatMoney(summary.orderValueTotal) : '-'}
          hint="Suma zamówień"
        />
        <ReportKpiCard
          label="Klienci"
          loading={summaryQuery.isLoading}
          value={summary ? formatNumber(summary.activeCustomerCount) : '-'}
          hint={summary ? `z ${formatNumber(summary.customerCount)} ogółem` : undefined}
        />
        <ReportKpiCard
          label="Produkty"
          loading={summaryQuery.isLoading}
          value={summary ? formatNumber(summary.activeProductCount) : '-'}
          hint={summary ? `z ${formatNumber(summary.productCount)} w katalogu` : undefined}
        />
        <ReportKpiCard
          label="Ukończone"
          loading={fulfillmentQuery.isLoading}
          value={completionPct == null ? '-' : `${formatNumber(completionPct, 0)}%`}
          hint={`Ostatnie ${RANGE_DAYS} dni`}
          tone={completionPct != null && completionPct >= 70 ? 'ok' : 'default'}
        />
        <ReportKpiCard
          label="Incydenty"
          loading={exceptionsQuery.isLoading}
          value={exceptions ? formatNumber(openExceptions) : '-'}
          hint={
            exceptions && exceptions.overdueOpenCount > 0
              ? `${formatNumber(exceptions.overdueOpenCount)} po terminie`
              : 'Otwarte i w toku'
          }
          tone={
            (exceptions?.overdueOpenCount ?? 0) > 0 ? 'bad' : openExceptions > 0 ? 'warn' : 'ok'
          }
        />
      </section>

      {visibleActions.length > 0 ? (
        <section className="grid grid-cols-2 gap-2 sm:grid-cols-3 xl:grid-cols-6">
          {visibleActions.map((action) => (
            <Button key={action.to} asChild variant="outline" className="h-auto justify-start gap-3 py-3">
              <Link to={action.to}>
                <action.icon className="text-primary size-5" />
                {action.label}
              </Link>
            </Button>
          ))}
        </section>
      ) : null}

      {canReports ? (
        <section className="grid gap-4 xl:grid-cols-[minmax(0,1.6fr)_minmax(16rem,0.8fr)]">
          <Card>
            <CardHeader className="border-b">
              <CardTitle>Przepływ realizacji</CardTitle>
              <CardAction>
                <Badge variant="outline">Ostatnie {RANGE_DAYS} dni</Badge>
              </CardAction>
            </CardHeader>
            <CardContent className="grid h-72 grid-rows-[auto_1fr] gap-3 pt-4">
              <div className="flex flex-wrap gap-x-6 gap-y-1 text-sm">
                <span className="flex items-center gap-2">
                  <span className="size-2 rounded-full" style={{ background: 'var(--color-chart-1)' }} />
                  Zamówienia
                  <span className="font-heading text-lg font-semibold tabular-nums">
                    {fulfillment ? formatNumber(totalOrders) : '-'}
                  </span>
                </span>
                <span className="flex items-center gap-2">
                  <span className="size-2 rounded-full" style={{ background: 'var(--color-chart-2)' }} />
                  Paczki
                  <span className="font-heading text-lg font-semibold tabular-nums">
                    {fulfillment ? formatNumber(totalPackages) : '-'}
                  </span>
                </span>
              </div>
              <div className="min-h-0">
              {fulfillmentQuery.isLoading ? <ChartSkeleton className="h-full" /> : null}
              {fulfillmentQuery.isSuccess && !hasTraffic ? (
                <OperationalEmptyState
                  variant="embedded"
                  icon={<ClipboardList />}
                  title="Brak ruchu w zakresie"
                  description="Nie było zamówień ani spakowanych paczek."
                />
              ) : null}
              {hasTraffic ? (
                <ResponsiveContainer width="100%" height="100%">
                  <AreaChart data={chartData} margin={{ top: 8, right: 8, left: 0, bottom: 0 }}>
                    <defs>
                      <linearGradient id="dashOrdersFill" x1="0" y1="0" x2="0" y2="1">
                        <stop offset="0%" stopColor="var(--color-chart-1)" stopOpacity={0.35} />
                        <stop offset="100%" stopColor="var(--color-chart-1)" stopOpacity={0.02} />
                      </linearGradient>
                      <linearGradient id="dashPackagesFill" x1="0" y1="0" x2="0" y2="1">
                        <stop offset="0%" stopColor="var(--color-chart-2)" stopOpacity={0.4} />
                        <stop offset="100%" stopColor="var(--color-chart-2)" stopOpacity={0.02} />
                      </linearGradient>
                    </defs>
                    <CartesianGrid strokeDasharray="3 3" stroke="var(--color-border)" />
                    <XAxis dataKey="day" tick={{ fontSize: 11 }} minTickGap={24} />
                    <YAxis allowDecimals={false} tick={{ fontSize: 11 }} width={32} />
                    <Tooltip content={<ReportChartTooltip />} />
                    <Area
                      type="monotone"
                      dataKey="orders"
                      name="Zamówienia"
                      stroke="var(--color-chart-1)"
                      fill="url(#dashOrdersFill)"
                      strokeWidth={2}
                    />
                    <Area
                      type="monotone"
                      dataKey="packages"
                      name="Paczki"
                      stroke="var(--color-chart-2)"
                      fill="url(#dashPackagesFill)"
                      strokeWidth={2}
                    />
                  </AreaChart>
                </ResponsiveContainer>
              ) : null}
              </div>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="border-b">
              <CardTitle>Struktura zamówień</CardTitle>
            </CardHeader>
            <CardContent className="h-72 pt-4">
              {fulfillmentQuery.isLoading ? <ChartSkeleton className="h-full" /> : null}
              {fulfillmentQuery.isSuccess && orderMix.length === 0 ? (
                <OperationalEmptyState
                  variant="embedded"
                  icon={<ClipboardList />}
                  title="Brak zamówień"
                  description="W ostatnich dniach nie przyjęto zamówień."
                />
              ) : null}
              {orderMix.length > 0 ? (
                <div className="grid h-full grid-rows-[1fr_auto] gap-2">
                  <div className="relative min-h-0">
                    <ResponsiveContainer width="100%" height="100%">
                      <PieChart>
                        <Pie data={orderMix} dataKey="value" nameKey="name" innerRadius={52} outerRadius={80} paddingAngle={2}>
                          {orderMix.map((slice) => (
                            <Cell key={slice.name} fill={slice.color} />
                          ))}
                        </Pie>
                        <Tooltip content={<ReportChartTooltip />} />
                      </PieChart>
                    </ResponsiveContainer>
                    <div className="pointer-events-none absolute inset-0 flex flex-col items-center justify-center">
                      <span className="font-heading text-2xl font-semibold tabular-nums">
                        {formatNumber(received)}
                      </span>
                      <span className="text-muted-foreground text-xs">
                          {received == 1
                              ? "zamówienie"
                              : received >= 2 && received <= 4
                                  ? "zamówienia" : "zamówień" }
                      </span>
                    </div>
                  </div>
                  <ul className="flex flex-wrap justify-center gap-x-4 gap-y-1 text-xs">
                    {orderMix.map((slice) => (
                      <li key={slice.name} className="flex items-center gap-1.5">
                        <span className="size-2 rounded-full" style={{ background: slice.color }} />
                        {slice.name}
                        <span className="font-medium tabular-nums">
                          {formatNumber(slice.value)} ({formatNumber((slice.value / received) * 100, 0)}%)
                        </span>
                      </li>
                    ))}
                  </ul>
                </div>
              ) : null}
            </CardContent>
          </Card>
        </section>
      ) : null}

      {canReports ? (
        <section className="grid gap-4 lg:grid-cols-3">
          <Card size="sm">
            <CardHeader className="border-b">
              <CardTitle>Stanowiska pakowania</CardTitle>
              <CardAction>
                <Button asChild variant="ghost" size="sm">
                  <Link to="/packing">
                    Pakowanie
                    <ArrowRight className="size-4" />
                  </Link>
                </Button>
              </CardAction>
            </CardHeader>
            <CardContent className="grid gap-3 pt-3">
              {packingQuery.isLoading
                ? Array.from({ length: 4 }).map((_, i) => (
                    <div key={i} className="grid gap-1.5" aria-hidden>
                      <div className="flex justify-between">
                        <Skeleton className="h-4 w-32" />
                        <Skeleton className="h-4 w-8" />
                      </div>
                      <Skeleton className="h-1.5 w-full" />
                    </div>
                  ))
                : null}
              {packingQuery.isSuccess && topStations.length === 0 ? (
                <OperationalEmptyState
                  variant="embedded"
                  icon={<Package />}
                  title="Brak spakowanych paczek"
                  description="W tym okresie nie ma danych stanowisk."
                />
              ) : null}
              {topStations.map((station) => (
                <div key={station.stationId} className="grid gap-1.5">
                  <div className="flex items-center justify-between gap-2 text-sm">
                    <span className="truncate">{station.stationName}</span>
                    <span className="tabular-nums">{formatNumber(station.packageCount)}</span>
                  </div>
                  <Progress value={(station.packageCount / maxStation) * 100} className="h-1.5" />
                </div>
              ))}
            </CardContent>
          </Card>

          <Card size="sm">
            <CardHeader className="border-b">
              <CardTitle>Linie przenośnika</CardTitle>
              <CardAction>
                <Button asChild variant="ghost" size="sm">
                  <Link to="/conveyors">
                    Sortownia
                    <ArrowRight className="size-4" />
                  </Link>
                </Button>
              </CardAction>
            </CardHeader>
            <CardContent className="grid gap-2 pt-3">
              {conveyorQuery.isLoading ? <BlockCardsSkeleton count={2} /> : null}
              {conveyorQuery.isSuccess && conveyor!.lines.length === 0 ? (
                <OperationalEmptyState
                  variant="embedded"
                  icon={<Truck />}
                  title="Brak linii przenośnika"
                  description="Nie skonfigurowano linii albo nie było ruchu."
                />
              ) : null}
              {(conveyor?.lines ?? []).slice(0, 4).map((line) => (
                <div key={line.lineId} className="flex items-center justify-between gap-2">
                  <div className="min-w-0">
                    <p className="truncate text-sm font-medium">{line.code} - {line.name}</p>
                    <p className="text-muted-foreground text-xs tabular-nums">
                      {formatNumber(line.shipmentCount)} wysyłek
                    </p>
                  </div>
                  <StatusBadge status={line.status} />
                </div>
              ))}
              {conveyorQuery.isSuccess && conveyor!.lines.length > 0 ? (
                <div className="border-border mt-1 border-t pt-3">
                  {conveyor!.unassignedShipments > 0 ? (
                    <Badge variant="destructive">
                      {formatNumber(conveyor!.unassignedShipments)} wysyłek czeka na przypisanie
                    </Badge>
                  ) : (
                    <p className="text-muted-foreground flex items-center gap-1.5 text-xs">
                      <CheckCircle2 className="text-[color:var(--pf-signal)] size-3.5" />
                      Wszystkie wysyłki przypisane do stref
                    </p>
                  )}
                </div>
              ) : null}
            </CardContent>
          </Card>

          <Card size="sm">
            <CardHeader className="border-b">
              <CardTitle>SLA incydentów</CardTitle>
              <CardAction>
                <Button asChild variant="ghost" size="sm">
                  <Link to="/exceptions">
                    Incydenty
                    <ArrowRight className="size-4" />
                  </Link>
                </Button>
              </CardAction>
            </CardHeader>
            <CardContent className="grid gap-3 pt-3">
              {exceptionsQuery.isLoading ? (
                <div className="grid gap-3" aria-hidden>
                  <Skeleton className="h-4 w-full" />
                  <Skeleton className="h-2 w-full" />
                  <div className="flex gap-2">
                    <Skeleton className="h-5 w-20 rounded-full" />
                    <Skeleton className="h-5 w-20 rounded-full" />
                    <Skeleton className="h-5 w-24 rounded-full" />
                  </div>
                </div>
              ) : null}
              {exceptionsQuery.isSuccess && totalExceptions === 0 ? (
                <OperationalEmptyState
                  variant="embedded"
                  icon={<Siren />}
                  title="Brak incydentów"
                  description="W tym okresie nie zgłoszono żadnych spraw."
                />
              ) : null}
              {exceptionsQuery.isSuccess && totalExceptions > 0 ? (
                <>
                  <div className="grid gap-1.5">
                    <div className="flex justify-between text-sm">
                      <span>Rozwiązane</span>
                      <span className="tabular-nums">{formatNumber(resolvedPct, 0)}%</span>
                    </div>
                    <Progress value={resolvedPct} className="h-2" />
                  </div>
                  <div className="flex flex-wrap gap-2">
                    <Badge variant="outline">Otwarte {formatNumber(exceptions!.openCount)}</Badge>
                    <Badge variant="secondary">W toku {formatNumber(exceptions!.inProgressCount)}</Badge>
                    <Badge variant={exceptions!.overdueOpenCount > 0 ? 'destructive' : 'outline'}>
                      Po terminie {formatNumber(exceptions!.overdueOpenCount)}
                    </Badge>
                  </div>
                  {exceptions!.averageResolutionHours != null ? (
                    <p className="text-muted-foreground text-xs">
                      Średni czas rozwiązania:{' '}
                      <span className="text-foreground font-medium tabular-nums">
                        {formatNumber(exceptions!.averageResolutionHours, 1)} h
                      </span>
                    </p>
                  ) : null}
                </>
              ) : null}
            </CardContent>
          </Card>
        </section>
      ) : null}

      <section className="grid min-h-0 gap-4 xl:grid-cols-[minmax(0,1.5fr)_minmax(14rem,0.7fr)]">
        <Card>
          <CardHeader className="border-b">
            <CardTitle>Ostatnie zamówienia</CardTitle>
            <CardAction>
              <Button asChild variant="ghost" size="sm">
                <Link to="/orders">
                  Zobacz więcej
                  <ArrowRight className="size-4" />
                </Link>
              </Button>
            </CardAction>
          </CardHeader>
          <CardContent>
            {summaryQuery.isLoading ? <FeedListSkeleton rows={5} /> : null}
            {summaryQuery.isSuccess && summary!.recentOrders.length === 0 ? (
              <OperationalEmptyState
                variant="embedded"
                icon={<ClipboardList />}
                title="Brak zamówień"
                description="Nowe zamówienia pojawią się tutaj po ich utworzeniu."
                action={
                  canCreateOrder ? (
                    <Button asChild size="sm">
                      <Link to="/orders">Nowe zamówienie</Link>
                    </Button>
                  ) : undefined
                }
              />
            ) : null}
            {summaryQuery.isSuccess ? (
              <ul className="divide-border divide-y">
                {summary!.recentOrders.map((order) => (
                  <li
                    key={order.id}
                    className="hover:bg-muted/40 flex flex-wrap items-center justify-between gap-3 py-3"
                  >
                    <div className="min-w-0">
                      <EntityLink kind="orders" id={order.id} className="text-sm font-medium tabular-nums">
                        {order.orderNumber}
                      </EntityLink>
                      <p className="text-muted-foreground truncate text-xs">
                        {order.customerName} · {formatDateTime(order.orderedAtUtc)}
                      </p>
                    </div>
                    <div className="flex shrink-0 items-center gap-3">
                      <StatusBadge status={order.status} />
                      <span className="min-w-[5.5rem] text-right text-sm font-medium tabular-nums">
                        {formatMoney(order.totalAmount)}
                      </span>
                    </div>
                  </li>
                ))}
              </ul>
            ) : null}
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="border-b">
            <CardTitle>Ostatni klienci</CardTitle>
            <CardAction>
              <Button asChild variant="ghost" size="sm">
                <Link to="/customers">
                  Zobacz więcej
                  <ArrowRight className="size-4" />
                </Link>
              </Button>
            </CardAction>
          </CardHeader>
          <CardContent>
            {summaryQuery.isLoading ? <FeedListSkeleton rows={4} /> : null}
            {summaryQuery.isSuccess && summary!.recentCustomers.length === 0 ? (
              <OperationalEmptyState
                variant="embedded"
                icon={<Users />}
                title="Brak klientów"
                description="Dodani klienci pojawią się na tej liście."
              />
            ) : null}
            {summaryQuery.isSuccess ? (
              <ul className="divide-border divide-y">
                {summary!.recentCustomers.map((customer) => (
                  <li key={customer.id} className="flex items-center justify-between gap-2 py-2.5">
                    <div className="min-w-0">
                      <p className="truncate text-sm font-medium">{customer.name}</p>
                      <p className="text-muted-foreground text-xs tabular-nums">{customer.code} · {formatDateTime(customer.lastOrderAtUtc)}
                      </p>
                    </div>
                    <Badge variant={customer.isActive ? 'secondary' : 'outline'}>
                      {customer.isActive ? 'Aktywny' : 'Nieaktywny'}
                    </Badge>
                  </li>
                ))}
              </ul>
            ) : null}
          </CardContent>
        </Card>
      </section>
    </div>
  )
}
