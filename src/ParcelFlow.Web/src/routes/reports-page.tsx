import { useEffect, useMemo, useState } from 'react'
import { Link } from '@tanstack/react-router'
import { useQuery } from '@tanstack/react-query'
import {
  AlertTriangle,
  ClipboardList,
  Download,
  Package,
  Siren,
  Truck,
} from 'lucide-react'
import { toast } from 'sonner'
import {
  Area,
  AreaChart,
  Bar,
  BarChart,
  Brush,
  CartesianGrid,
  Cell,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { Progress } from '@/components/ui/progress'
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import { ChartSkeleton, TableListSkeleton } from '@/components/skeletons'
import {
  fetchConveyorReport,
  fetchExceptionSlaReport,
  fetchFulfillmentReport,
  fetchPackingStationReport,
  fulfillmentCsvUrl,
} from '@/features/reports/api'
import { ReportChartTooltip } from '@/features/reports/report-chart-tooltip'
import { ReportKpiCard } from '@/features/reports/report-kpi-card'
import { defaultReportRange, formatPlDate, formatPlRange, rangeEndingToday } from '@/features/reports/range'
import { ordersExportUrl } from '@/features/orders/api'
import { apiFetchBlob } from '@/lib/api/client'
import { isApiProblemError } from '@/lib/api/errors'
import { downloadBlob } from '@/lib/blobs'
import { formatNumber } from '@/lib/format'
import { queryKeys } from '@/lib/query-keys'
import { cn } from '@/lib/utils'

const CHART_COLORS = [
  'var(--color-chart-1)',
  'var(--color-chart-2)',
  'var(--color-chart-3)',
  'var(--color-chart-4)',
  'var(--color-chart-5)',
]

const PRESETS = [
  { label: '7 dni', days: 7 },
  { label: '30 dni', days: 30 },
  { label: '60 dni', days: 60 },
] as const

function errorMessage(error: unknown) {
  if (isApiProblemError(error)) {
    return error.problem.detail ?? error.message
  }
  return error instanceof Error ? error.message : 'Nieznany błąd'
}

function pct(part: number, whole: number) {
  if (whole <= 0) return null
  return (part / whole) * 100
}

type BrushSelection = { startIndex: number; endIndex: number }

export function ReportsPage() {
  const initial = useMemo(() => defaultReportRange(60), [])
  const [from, setFrom] = useState(initial.from)
  const [to, setTo] = useState(initial.to)
  const [brush, setBrush] = useState<BrushSelection | null>(null)
  const [exporting, setExporting] = useState<'fulfillment' | 'orders' | null>(null)

  const fulfillmentQuery = useQuery({
    queryKey: queryKeys.reports.fulfillment(from, to),
    queryFn: () => fetchFulfillmentReport(from, to),
    staleTime: 60_000,
  })
  const packingQuery = useQuery({
    queryKey: queryKeys.reports.packing(from, to),
    queryFn: () => fetchPackingStationReport(from, to),
    staleTime: 60_000,
  })
  const conveyorQuery = useQuery({
    queryKey: queryKeys.reports.conveyor(from, to),
    queryFn: () => fetchConveyorReport(from, to),
    staleTime: 60_000,
  })
  const exceptionsQuery = useQuery({
    queryKey: queryKeys.reports.exceptionsSla(from, to),
    queryFn: () => fetchExceptionSlaReport(from, to),
    staleTime: 60_000,
  })

  const fulfillment = fulfillmentQuery.data
  const packing = packingQuery.data
  const conveyor = conveyorQuery.data
  const exceptions = exceptionsQuery.data

  const chartData = useMemo(
    () =>
      fulfillment?.throughputByDay.map((d) => ({
        dayIso: d.day,
        day: formatPlDate(d.day),
        orders: d.ordersReceived,
        packages: d.packagesPacked,
      })) ?? [],
    [fulfillment?.throughputByDay],
  )

  useEffect(() => {
    setBrush(null)
  }, [from, to, chartData.length])

  const brushSelection = useMemo(() => {
    if (!brush || chartData.length === 0) return null
    const start = Math.min(brush.startIndex, brush.endIndex)
    const end = Math.max(brush.startIndex, brush.endIndex)
    const fromIso = chartData[start]?.dayIso
    const toIso = chartData[end]?.dayIso
    if (!fromIso || !toIso) return null
    const isFullRange = start === 0 && end === chartData.length - 1
    const differsFromFilters = fromIso !== from || toIso !== to
    return { start, end, fromIso, toIso, isFullRange, differsFromFilters }
  }, [brush, chartData, from, to])

  const applyBrushRange = () => {
    if (!brushSelection || !brushSelection.differsFromFilters) return
    setFrom(brushSelection.fromIso)
    setTo(brushSelection.toIso)
  }

  const resetBrush = () => {
    if (chartData.length === 0) {
      setBrush(null)
      return
    }
    setBrush({ startIndex: 0, endIndex: chartData.length - 1 })
  }

  const packagesPacked =
    fulfillment?.throughputByDay.reduce((sum, day) => sum + day.packagesPacked, 0) ?? 0
  const completionPct = fulfillment
    ? pct(fulfillment.ordersCompleted, fulfillment.ordersReceived)
    : null
  const openExceptions =
    (exceptions?.openCount ?? 0) + (exceptions?.inProgressCount ?? 0)
  const slaTone =
    (exceptions?.overdueOpenCount ?? 0) > 0
      ? 'bad'
      : openExceptions > 0
        ? 'warn'
        : 'ok'

  const maxStationPackages = Math.max(1, ...(packing?.stations.map((s) => s.packageCount) ?? [1]))
  const maxZoneShipments = Math.max(1, ...(conveyor?.zones.map((z) => z.shipmentCount) ?? [1]))

  const exceptionMix = exceptions
    ? [
        { name: 'Otwarte', value: exceptions.openCount, color: 'var(--color-chart-2)' },
        { name: 'W toku', value: exceptions.inProgressCount, color: 'var(--color-chart-4)' },
        { name: 'Zamknięte', value: exceptions.resolvedCount, color: 'var(--color-chart-3)' },
      ].filter((row) => row.value > 0)
    : []

  const isPresetActive = (days: number) => {
    const preset = rangeEndingToday(days)
    return preset.from === from && preset.to === to
  }

  const applyPreset = (days: number) => {
    const next = rangeEndingToday(days)
    setFrom(next.from)
    setTo(next.to)
  }

  const anyError =
    fulfillmentQuery.isError ||
    packingQuery.isError ||
    conveyorQuery.isError ||
    exceptionsQuery.isError

  async function downloadCsv(kind: 'fulfillment' | 'orders') {
    if (exporting) return
    setExporting(kind)
    try {
      const path =
        kind === 'fulfillment' ? fulfillmentCsvUrl(from, to) : ordersExportUrl()
      const fileName =
        kind === 'fulfillment'
          ? `realizacja-${from}_${to}.csv`
          : `zamowienia-${from}_${to}.csv`
      const blob = await apiFetchBlob(path, { headers: { Accept: 'text/csv' } })
      downloadBlob(blob, fileName)
    } catch (error) {
      toast.error(errorMessage(error))
    } finally {
      setExporting(null)
    }
  }

  return (
    <div className="grid gap-6">
      <PageHeader
        title="Raporty operacyjne"
        description="Pulpit hali: realizacja, pakowanie, sortownia i SLA incydentów z danych SQL Server."
        actions={
          <div className="flex flex-wrap gap-2">
            <Button
              type="button"
              variant="outline"
              size="sm"
              disabled={exporting !== null}
              onClick={() => void downloadCsv('fulfillment')}
            >
              <Download className="size-4" />
              {exporting === 'fulfillment' ? 'Pobieranie…' : 'CSV realizacji'}
            </Button>
            <Button
              type="button"
              variant="outline"
              size="sm"
              disabled={exporting !== null}
              onClick={() => void downloadCsv('orders')}
            >
              <Download className="size-4" />
              {exporting === 'orders' ? 'Pobieranie…' : 'CSV zamówienia'}
            </Button>
          </div>
        }
      />

      <Card size="sm">
        <CardContent className="flex flex-wrap items-end gap-3 pt-1">
          <div className="grid gap-1.5">
            <Label htmlFor="from">Od</Label>
            <Input id="from" type="date" value={from} onChange={(e) => setFrom(e.target.value)} />
          </div>
          <div className="grid gap-1.5">
            <Label htmlFor="to">Do</Label>
            <Input id="to" type="date" value={to} onChange={(e) => setTo(e.target.value)} />
          </div>
          <div className="flex flex-wrap gap-1.5 pb-0.5">
            {PRESETS.map((preset) => (
              <Button
                key={preset.days}
                type="button"
                size="sm"
                variant={isPresetActive(preset.days) ? 'default' : 'outline'}
                onClick={() => applyPreset(preset.days)}
              >
                {preset.label}
              </Button>
            ))}
          </div>
          <p className="text-muted-foreground pb-1 text-xs">{formatPlRange(from, to)}</p>
        </CardContent>
      </Card>

      {anyError ? (
        <Alert variant="destructive">
          <AlertTriangle />
          <AlertTitle>Nie udało się wczytać części raportów</AlertTitle>
          <AlertDescription className="flex flex-wrap items-center gap-3">
            {[fulfillmentQuery.error, packingQuery.error, conveyorQuery.error, exceptionsQuery.error]
              .filter(Boolean)
              .slice(0, 1)
              .map((err, i) => (
                <span key={i}>{errorMessage(err)}</span>
              ))}
            <Button
              type="button"
              size="sm"
              variant="outline"
              onClick={() => {
                void fulfillmentQuery.refetch()
                void packingQuery.refetch()
                void conveyorQuery.refetch()
                void exceptionsQuery.refetch()
              }}
            >
              Ponów
            </Button>
          </AlertDescription>
        </Alert>
      ) : null}

      <section className="grid gap-3 sm:grid-cols-2 xl:grid-cols-6">
        <ReportKpiCard
          label="Przyjęte"
          value={fulfillment ? formatNumber(fulfillment.ordersReceived) : '-'}
          hint="Zamówienia w zakresie"
        />
        <ReportKpiCard
          label="Ukończone"
          value={completionPct == null ? '-' : `${formatNumber(completionPct, 0)}%`}
          hint={
            fulfillment
              ? `${formatNumber(fulfillment.ordersCompleted)} spakowanych/wysłanych`
              : undefined
          }
          tone={completionPct != null && completionPct >= 70 ? 'ok' : 'default'}
        />
        <ReportKpiCard
          label="Śr. czas"
          value={
            fulfillment?.averageOrderToPackageHours == null
              ? '-'
              : `${formatNumber(fulfillment.averageOrderToPackageHours, 1)} h`
          }
          hint="Zamówienie → paczka"
        />
        <ReportKpiCard
          label="Paczki"
          value={formatNumber(packagesPacked)}
          hint="Spakowane w zakresie"
        />
        <ReportKpiCard
          label="Incydenty"
          value={exceptions ? formatNumber(openExceptions) : '-'}
          hint={
            exceptions
              ? `${formatNumber(exceptions.resolvedCount)} zamkniętych`
              : undefined
          }
          tone={openExceptions > 0 ? 'warn' : 'ok'}
        />
        <ReportKpiCard
          label="Po SLA"
          value={exceptions ? formatNumber(exceptions.overdueOpenCount) : '-'}
          hint={
            exceptions?.averageResolutionHours != null
              ? `śr. rozwiązanie ${formatNumber(exceptions.averageResolutionHours, 1)} h`
              : 'Otwarte poza terminem'
          }
          tone={slaTone}
        />
      </section>

      <Card>
        <CardHeader className="border-b">
          <div className="flex flex-wrap items-start justify-between gap-3">
            <div className="space-y-1">
              <CardTitle>Przepływ realizacji</CardTitle>
              <CardDescription>
                Zamówienia i paczki dzień po dniu. Przeciągnij uchwyty na pasku poniżej, żeby
                zaznaczyć okres.
              </CardDescription>
            </div>
            {brushSelection && brushSelection.differsFromFilters ? (
              <div className="flex flex-wrap items-center gap-2">
                <p className="text-muted-foreground text-xs tabular-nums">
                  Zaznaczono: {formatPlRange(brushSelection.fromIso, brushSelection.toIso)}
                </p>
                <Button type="button" size="sm" onClick={applyBrushRange}>
                  Zastosuj okres
                </Button>
                <Button type="button" size="sm" variant="outline" onClick={resetBrush}>
                  Resetuj
                </Button>
              </div>
            ) : null}
          </div>
        </CardHeader>
        <CardContent className="h-96 pt-4">
          {fulfillmentQuery.isLoading ? <ChartSkeleton className="h-full" /> : null}
          {!fulfillmentQuery.isLoading && chartData.every((d) => d.orders === 0 && d.packages === 0) ? (
            <OperationalEmptyState
              icon={<ClipboardList />}
              title="Brak ruchu w zakresie"
              description="Zmień daty albo spakuj zamówienia w wybranym okresie."
            />
          ) : null}
          {chartData.some((d) => d.orders > 0 || d.packages > 0) ? (
            <ResponsiveContainer width="100%" height="100%">
              <AreaChart
                key={`${from}:${to}:${chartData.length}`}
                data={chartData}
                margin={{ top: 8, right: 8, left: 0, bottom: 0 }}
              >
                <defs>
                  <linearGradient id="ordersFill" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="0%" stopColor="var(--color-chart-1)" stopOpacity={0.35} />
                    <stop offset="100%" stopColor="var(--color-chart-1)" stopOpacity={0.02} />
                  </linearGradient>
                  <linearGradient id="packagesFill" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="0%" stopColor="var(--color-chart-2)" stopOpacity={0.4} />
                    <stop offset="100%" stopColor="var(--color-chart-2)" stopOpacity={0.02} />
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" stroke="var(--color-border)" />
                <XAxis
                  dataKey="day"
                  tick={{ fontSize: 11 }}
                  interval="equidistantPreserveStart"
                  minTickGap={28}
                />
                <YAxis allowDecimals={false} tick={{ fontSize: 11 }} width={32} />
                <Tooltip content={<ReportChartTooltip />} />
                <Area
                  type="monotone"
                  dataKey="orders"
                  name="Zamówienia"
                  stroke="var(--color-chart-1)"
                  fill="url(#ordersFill)"
                  strokeWidth={2}
                />
                <Area
                  type="monotone"
                  dataKey="packages"
                  name="Paczki"
                  stroke="var(--color-chart-2)"
                  fill="url(#packagesFill)"
                  strokeWidth={2}
                />
                <Brush
                  dataKey="day"
                  height={36}
                  travellerWidth={10}
                  stroke="var(--color-chart-2)"
                  fill="color-mix(in oklch, var(--color-muted) 80%, transparent)"
                  startIndex={brush?.startIndex}
                  endIndex={brush?.endIndex}
                  alwaysShowText
                  onChange={(next) => {
                    setBrush({
                      startIndex: next.startIndex,
                      endIndex: next.endIndex,
                    })
                  }}
                  tickFormatter={(value) => String(value)}
                >
                  <AreaChart data={chartData}>
                    <Area
                      type="monotone"
                      dataKey="packages"
                      stroke="var(--color-chart-2)"
                      fill="var(--color-chart-2)"
                      fillOpacity={0.25}
                      isAnimationActive={false}
                    />
                  </AreaChart>
                </Brush>
              </AreaChart>
            </ResponsiveContainer>
          ) : null}
        </CardContent>
      </Card>

      <Tabs defaultValue="packing" className="gap-4">
        <TabsList variant="line" className="w-full justify-start overflow-x-auto">
          <TabsTrigger value="packing">
            <Package />
            Pakowanie
          </TabsTrigger>
          <TabsTrigger value="sorting">
            <Truck />
            Sortownia
          </TabsTrigger>
          <TabsTrigger value="exceptions">
            <Siren />
            Incydenty i SLA
          </TabsTrigger>
        </TabsList>

        <TabsContent value="packing" className="grid gap-4">
          <Card>
            <CardHeader className="border-b">
              <CardTitle>Stanowiska pakowania</CardTitle>
              <CardDescription>
                Wolumen paczek i średni czas od zamówienia do spakowania.
              </CardDescription>
            </CardHeader>
            <CardContent className="pt-4">
              {packingQuery.isLoading ? <TableListSkeleton columns={4} rows={4} /> : null}
              {!packingQuery.isLoading && (packing?.stations.length ?? 0) === 0 ? (
                <OperationalEmptyState
                  icon={<Package />}
                  title="Brak spakowanych paczek"
                  description="W wybranym zakresie nie ma danych stanowisk."
                />
              ) : null}
              {(packing?.stations.length ?? 0) > 0 ? (
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Stanowisko</TableHead>
                      <TableHead>Operator</TableHead>
                      <TableHead className="w-[40%]">Udział</TableHead>
                      <TableHead className="text-right">Paczki</TableHead>
                      <TableHead className="text-right">Śr. min</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {packing!.stations.map((station) => (
                      <TableRow key={station.stationId}>
                        <TableCell className="font-medium">{station.stationName}</TableCell>
                        <TableCell>{station.operatorName ?? '-'}</TableCell>
                        <TableCell>
                          <Progress
                            value={(station.packageCount / maxStationPackages) * 100}
                            className="h-1.5"
                          />
                        </TableCell>
                        <TableCell className="text-right tabular-nums">
                          {formatNumber(station.packageCount)}
                        </TableCell>
                        <TableCell className="text-right tabular-nums">
                          {station.averagePackMinutes == null
                            ? '-'
                            : formatNumber(station.averagePackMinutes, 1)}
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              ) : null}
            </CardContent>
          </Card>
        </TabsContent>

        <TabsContent value="sorting" className="grid gap-4 xl:grid-cols-2">
          <Card>
            <CardHeader className="border-b">
              <CardTitle>Linie przenośnika</CardTitle>
              <CardDescription>
                Nieprzypisane wysyłki: {formatNumber(conveyor?.unassignedShipments ?? 0)} · paczki z
                incydentem: {formatNumber(conveyor?.exceptionLinkedPackages ?? 0)}
              </CardDescription>
            </CardHeader>
            <CardContent className="grid gap-3 pt-4">
              {conveyorQuery.isLoading ? <TableListSkeleton columns={2} rows={3} /> : null}
              {!conveyorQuery.isLoading && (conveyor?.lines.length ?? 0) === 0 ? (
                <OperationalEmptyState
                  icon={<Truck />}
                  title="Brak danych sortowni"
                  description="Brak linii lub ruchu w wybranym zakresie."
                />
              ) : null}
              {(conveyor?.lines ?? []).map((line) => (
                <div
                  key={line.lineId}
                  className="border-border flex items-center justify-between gap-3 rounded-lg border px-3 py-2.5"
                >
                  <div className="min-w-0">
                    <p className="truncate text-sm font-medium">
                      {line.code} - {line.name}
                    </p>
                    <p className="text-muted-foreground text-xs tabular-nums">
                      {formatNumber(line.zoneCount)} stref · {formatNumber(line.shipmentCount)}{' '}
                      wysyłek
                    </p>
                  </div>
                  <StatusBadge status={line.status} />
                </div>
              ))}
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="border-b">
              <CardTitle>Obciążenie stref</CardTitle>
              <CardDescription>Wysyłki ze zdarzeniem w wybranym okresie.</CardDescription>
            </CardHeader>
            <CardContent className="grid gap-3 pt-4">
              {(conveyor?.zones ?? []).length === 0 && !conveyorQuery.isLoading ? (
                <p className="text-muted-foreground text-sm">Brak stref.</p>
              ) : null}
              {(conveyor?.zones ?? []).map((zone) => (
                <div key={zone.zoneId} className="grid gap-1.5">
                  <div className="flex items-center justify-between gap-2 text-sm">
                    <span className="truncate">
                      {zone.lineCode}/{zone.code}{' '}
                      <span className="text-muted-foreground">- {zone.name}</span>
                    </span>
                    <span className="tabular-nums">{formatNumber(zone.shipmentCount)}</span>
                  </div>
                  <Progress
                    value={(zone.shipmentCount / maxZoneShipments) * 100}
                    className="h-1.5"
                  />
                </div>
              ))}
            </CardContent>
          </Card>
        </TabsContent>

        <TabsContent value="exceptions" className="grid gap-4 xl:grid-cols-[minmax(0,0.9fr)_minmax(0,1.1fr)]">
          <Card>
            <CardHeader className="border-b">
              <CardTitle>Stan spraw</CardTitle>
              <CardDescription className="flex flex-wrap items-center gap-2">
                Po terminie: {formatNumber(exceptions?.overdueOpenCount ?? 0)}
                <Button asChild variant="ghost" size="sm">
                  <Link to="/exceptions">Otwórz listę</Link>
                </Button>
              </CardDescription>
            </CardHeader>
            <CardContent className="h-64 pt-4">
              {exceptionsQuery.isLoading ? <ChartSkeleton className="h-full" /> : null}
              {!exceptionsQuery.isLoading && exceptionMix.length === 0 ? (
                <OperationalEmptyState
                  icon={<Siren />}
                  title="Brak incydentów w zakresie"
                  description="Nie ma otwartych ani zamkniętych spraw w wybranych datach."
                />
              ) : null}
              {exceptionMix.length > 0 ? (
                <div className="grid h-full grid-rows-[1fr_auto] gap-2">
                  <ResponsiveContainer width="100%" height="100%">
                    <PieChart>
                      <Pie
                        data={exceptionMix}
                        dataKey="value"
                        nameKey="name"
                        innerRadius={52}
                        outerRadius={78}
                        paddingAngle={2}
                      >
                        {exceptionMix.map((slice) => (
                          <Cell key={slice.name} fill={slice.color} />
                        ))}
                      </Pie>
                      <Tooltip content={<ReportChartTooltip />} />
                    </PieChart>
                  </ResponsiveContainer>
                  <ul className="flex flex-wrap justify-center gap-3 pb-1 text-xs">
                    {exceptionMix.map((slice) => (
                      <li key={slice.name} className="flex items-center gap-1.5">
                        <span className="size-2 rounded-full" style={{ background: slice.color }} />
                        {slice.name}{' '}
                        <span className="tabular-nums">{formatNumber(slice.value)}</span>
                      </li>
                    ))}
                  </ul>
                </div>
              ) : null}
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="border-b">
              <CardTitle>Przyczyny</CardTitle>
              <CardDescription>
                Śr. rozwiązanie:{' '}
                {exceptions?.averageResolutionHours == null
                  ? '-'
                  : `${formatNumber(exceptions.averageResolutionHours, 1)} h`}
              </CardDescription>
            </CardHeader>
            <CardContent className="h-64 pt-4">
              {(exceptions?.byReason.length ?? 0) === 0 && !exceptionsQuery.isLoading ? (
                <p className="text-muted-foreground text-sm">Brak rozkładu przyczyn.</p>
              ) : null}
              {(exceptions?.byReason.length ?? 0) > 0 ? (
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart
                    data={exceptions!.byReason}
                    layout="vertical"
                    margin={{ top: 4, right: 12, left: 8, bottom: 4 }}
                  >
                    <CartesianGrid strokeDasharray="3 3" stroke="var(--color-border)" horizontal={false} />
                    <XAxis type="number" allowDecimals={false} tick={{ fontSize: 11 }} />
                    <YAxis
                      type="category"
                      dataKey="reason"
                      width={120}
                      tick={{ fontSize: 11 }}
                    />
                    <Tooltip content={<ReportChartTooltip />} />
                    <Bar dataKey="count" name="Liczba" radius={[0, 4, 4, 0]}>
                      {exceptions!.byReason.map((_, index) => (
                        <Cell
                          key={index}
                          fill={CHART_COLORS[index % CHART_COLORS.length]}
                          className={cn(index === 0 && 'opacity-100')}
                        />
                      ))}
                    </Bar>
                  </BarChart>
                </ResponsiveContainer>
              ) : null}
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  )
}
