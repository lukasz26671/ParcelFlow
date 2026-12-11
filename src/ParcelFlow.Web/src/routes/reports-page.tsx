import { useMemo, useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import {
  createColumnHelper,
  flexRender,
  getCoreRowModel,
  useReactTable,
} from '@tanstack/react-table'
import {
  Bar,
  BarChart,
  CartesianGrid,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import { Download } from 'lucide-react'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { PageHeader } from '@/components/PageHeader'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { ChartSkeleton, TableListSkeleton } from '@/components/skeletons'
import {
  fetchConveyorReport,
  fetchExceptionSlaReport,
  fetchFulfillmentReport,
  fetchPackingStationReport,
  fulfillmentCsvUrl,
  type PackingStationStat,
} from '@/features/reports/api'
import { ordersExportUrl } from '@/features/orders/api'
import { resolveApiPath } from '@/lib/api/client'
import { statusLabel } from '@/lib/status'
import { ClipboardList } from 'lucide-react'

function apiHref(path: string) {
  const base = (import.meta.env.VITE_API_BASE_URL as string | undefined)?.replace(/\/$/, '') ?? ''
  return `${base}${resolveApiPath(path)}`
}

function defaultRange() {
  const to = new Date()
  const from = new Date()
  from.setUTCDate(from.getUTCDate() - 60)
  return {
    from: from.toISOString().slice(0, 10),
    to: to.toISOString().slice(0, 10),
  }
}

function formatPlDate(isoDay: string) {
  const [y, m, d] = isoDay.split('-').map(Number)
  if (!y || !m || !d) return isoDay
  return new Date(Date.UTC(y, m - 1, d)).toLocaleDateString('pl-PL', {
    day: '2-digit',
    month: 'short',
  })
}

const stationHelper = createColumnHelper<PackingStationStat>()
const stationColumns = [
  stationHelper.accessor('stationName', { header: 'Stanowisko' }),
  stationHelper.accessor('operatorName', {
    header: 'Operator',
    cell: (info) => info.getValue() ?? '—',
  }),
  stationHelper.accessor('packageCount', { header: 'Paczki' }),
  stationHelper.accessor('averagePackMinutes', {
    header: 'Śr. czas (min)',
    cell: (info) => {
      const v = info.getValue()
      return v == null ? '—' : v.toLocaleString('pl-PL', { maximumFractionDigits: 1 })
    },
  }),
]

export function ReportsPage() {
  const initial = useMemo(() => defaultRange(), [])
  const [from, setFrom] = useState(initial.from)
  const [to, setTo] = useState(initial.to)

  const fulfillmentQuery = useQuery({
    queryKey: ['reports', 'fulfillment', from, to],
    queryFn: () => fetchFulfillmentReport(from, to),
  })
  const packingQuery = useQuery({
    queryKey: ['reports', 'packing', from, to],
    queryFn: () => fetchPackingStationReport(from, to),
  })
  const conveyorQuery = useQuery({
    queryKey: ['reports', 'conveyor', from, to],
    queryFn: () => fetchConveyorReport(from, to),
  })
  const exceptionsQuery = useQuery({
    queryKey: ['reports', 'exceptions-sla', from, to],
    queryFn: () => fetchExceptionSlaReport(from, to),
  })

  const packingTable = useReactTable({
    data: packingQuery.data?.stations ?? [],
    columns: stationColumns,
    getCoreRowModel: getCoreRowModel(),
  })

  const chartData =
    fulfillmentQuery.data?.throughputByDay.map((d) => ({
      day: formatPlDate(d.day),
      orders: d.ordersReceived,
      packages: d.packagesPacked,
    })) ?? []

  const periodLabel = `${new Date(from).toLocaleDateString('pl-PL')} – ${new Date(to).toLocaleDateString('pl-PL')}`

  return (
    <div className="grid gap-6">
      <PageHeader
        title="Raporty"
        description="Cztery raporty operacyjne hali: realizacja, pakowanie, sortownia i incydenty."
        actions={
          <div className="flex flex-wrap gap-2">
            <Button asChild variant="outline" size="sm">
              <a href={apiHref(fulfillmentCsvUrl(from, to))}>
                <Download className="size-4" />
                CSV realizacji
              </a>
            </Button>
            <Button asChild variant="outline" size="sm">
              <a href={apiHref(ordersExportUrl())}>
                <Download className="size-4" />
                CSV zamówienia
              </a>
            </Button>
          </div>
        }
      />

      <Card>
        <CardContent className="flex flex-wrap items-end gap-4 pt-6">
          <div className="grid gap-2">
            <Label htmlFor="from">Od</Label>
            <Input id="from" type="date" value={from} onChange={(e) => setFrom(e.target.value)} />
          </div>
          <div className="grid gap-2">
            <Label htmlFor="to">Do</Label>
            <Input id="to" type="date" value={to} onChange={(e) => setTo(e.target.value)} />
          </div>
          <p className="text-muted-foreground pb-2 text-xs">
            Zakres: {periodLabel}. Dane z API ParcelFlow (bez trendów sztucznych).
          </p>
        </CardContent>
      </Card>

      <div className="grid gap-4 xl:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>1. Wydajność realizacji zamówień</CardTitle>
            <CardDescription>
              Ile zamówień przyjęto i ile domknięto w okresie; średni czas od zamówienia do
              paczki. Otrzymane/ukończone:{' '}
              {fulfillmentQuery.data?.ordersReceived?.toLocaleString('pl-PL') ?? '—'} /{' '}
              {fulfillmentQuery.data?.ordersCompleted?.toLocaleString('pl-PL') ?? '—'}; śr.
              zamówienie→paczka:{' '}
              {fulfillmentQuery.data?.averageOrderToPackageHours != null
                ? `${fulfillmentQuery.data.averageOrderToPackageHours.toLocaleString('pl-PL', { maximumFractionDigits: 2 })} h`
                : '—'}
            </CardDescription>
          </CardHeader>
          <CardContent className="h-64">
            {fulfillmentQuery.isLoading ? <ChartSkeleton className="h-full" /> : null}
            {fulfillmentQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Błąd raportu realizacji</AlertTitle>
                <AlertDescription>
                  {fulfillmentQuery.error instanceof Error
                    ? fulfillmentQuery.error.message
                    : 'Nieznany błąd'}
                </AlertDescription>
              </Alert>
            ) : null}
            {!fulfillmentQuery.isLoading && !fulfillmentQuery.isError && chartData.length === 0 ? (
              <OperationalEmptyState
                icon={<ClipboardList />}
                title="Brak danych w zakresie"
                description="Zmień daty albo spakuj zamówienia w wybranym okresie."
              />
            ) : null}
            {chartData.length > 0 ? (
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={chartData}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="day" />
                  <YAxis allowDecimals={false} />
                  <Tooltip />
                  <Bar dataKey="orders" fill="var(--color-chart-1)" name="Zamówienia" radius={4} />
                  <Bar dataKey="packages" fill="var(--color-chart-2)" name="Paczki" radius={4} />
                </BarChart>
              </ResponsiveContainer>
            ) : null}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>2. Wydajność stanowisk pakowania</CardTitle>
            <CardDescription>
              Ile paczek spakowano na stanowisku, kto pakował i jaki był średni czas pakowania
              (minuty).
            </CardDescription>
          </CardHeader>
          <CardContent>
            {packingQuery.isLoading ? <TableListSkeleton columns={4} rows={4} /> : null}
            {packingQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Błąd raportu pakowania</AlertTitle>
                <AlertDescription>
                  {packingQuery.error instanceof Error
                    ? packingQuery.error.message
                    : 'Nieznany błąd'}
                </AlertDescription>
              </Alert>
            ) : null}
            {!packingQuery.isLoading &&
            !packingQuery.isError &&
            (packingQuery.data?.stations.length ?? 0) === 0 ? (
              <OperationalEmptyState
                icon={<ClipboardList />}
                title="Brak spakowanych paczek"
                description="W wybranym zakresie nie ma danych stanowisk."
              />
            ) : null}
            {(packingQuery.data?.stations.length ?? 0) > 0 ? (
              <table className="w-full text-sm">
                <thead>
                  {packingTable.getHeaderGroups().map((headerGroup) => (
                    <tr key={headerGroup.id} className="border-b text-left">
                      {headerGroup.headers.map((header) => (
                        <th key={header.id} className="px-2 py-2 font-medium">
                          {flexRender(header.column.columnDef.header, header.getContext())}
                        </th>
                      ))}
                    </tr>
                  ))}
                </thead>
                <tbody>
                  {packingTable.getRowModel().rows.map((row) => (
                    <tr key={row.id} className="border-b">
                      {row.getVisibleCells().map((cell) => (
                        <td key={cell.id} className="px-2 py-2">
                          {flexRender(cell.column.columnDef.cell, cell.getContext())}
                        </td>
                      ))}
                    </tr>
                  ))}
                </tbody>
              </table>
            ) : null}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>3. Wydajność sortowni</CardTitle>
            <CardDescription>
              Stan linii i stref oraz obciążenie wysyłkami. Nieprzypisane wysyłki:{' '}
              {conveyorQuery.data?.unassignedShipments?.toLocaleString('pl-PL') ?? '—'}; paczki z
              incydentem:{' '}
              {conveyorQuery.data?.exceptionLinkedPackages?.toLocaleString('pl-PL') ?? '—'}
            </CardDescription>
          </CardHeader>
          <CardContent className="grid gap-3 text-sm">
            {conveyorQuery.isLoading ? <TableListSkeleton columns={2} rows={3} /> : null}
            {conveyorQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Błąd raportu sortowni</AlertTitle>
                <AlertDescription>
                  {conveyorQuery.error instanceof Error
                    ? conveyorQuery.error.message
                    : 'Nieznany błąd'}
                </AlertDescription>
              </Alert>
            ) : null}
            {!conveyorQuery.isLoading &&
            !conveyorQuery.isError &&
            (conveyorQuery.data?.lines.length ?? 0) === 0 ? (
              <OperationalEmptyState
                icon={<ClipboardList />}
                title="Brak danych sortowni"
                description="Brak linii lub ruchu w wybranym zakresie."
              />
            ) : null}
            {(conveyorQuery.data?.lines ?? []).map((line) => (
              <div key={line.lineId} className="flex justify-between gap-2 border-b py-1">
                <span>
                  {line.code} — {line.name} ({statusLabel(line.status)})
                </span>
                <span className="tabular-nums">
                  {line.shipmentCount.toLocaleString('pl-PL')} wysyłek /{' '}
                  {line.zoneCount.toLocaleString('pl-PL')} stref
                </span>
              </div>
            ))}
            {(conveyorQuery.data?.zones ?? []).map((zone) => (
              <div key={zone.zoneId} className="text-muted-foreground flex justify-between gap-2">
                <span>
                  {zone.lineCode}/{zone.code}
                </span>
                <span className="tabular-nums">{zone.shipmentCount.toLocaleString('pl-PL')}</span>
              </div>
            ))}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>4. Incydenty i SLA</CardTitle>
            <CardDescription>
              Otwarte {exceptionsQuery.data?.openCount?.toLocaleString('pl-PL') ?? '—'} · W toku{' '}
              {exceptionsQuery.data?.inProgressCount?.toLocaleString('pl-PL') ?? '—'} · Zamknięte{' '}
              {exceptionsQuery.data?.resolvedCount?.toLocaleString('pl-PL') ?? '—'} · Po terminie{' '}
              {exceptionsQuery.data?.overdueOpenCount?.toLocaleString('pl-PL') ?? '—'} · śr. rozwiązania{' '}
              {exceptionsQuery.data?.averageResolutionHours != null
                ? `${exceptionsQuery.data.averageResolutionHours.toLocaleString('pl-PL', { maximumFractionDigits: 2 })} h`
                : '—'}
            </CardDescription>
          </CardHeader>
          <CardContent className="h-56">
            {exceptionsQuery.isLoading ? <ChartSkeleton className="h-full" /> : null}
            {exceptionsQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Błąd raportu incydentów</AlertTitle>
                <AlertDescription>
                  {exceptionsQuery.error instanceof Error
                    ? exceptionsQuery.error.message
                    : 'Nieznany błąd'}
                </AlertDescription>
              </Alert>
            ) : null}
            {!exceptionsQuery.isLoading &&
            !exceptionsQuery.isError &&
            (exceptionsQuery.data?.byReason.length ?? 0) === 0 ? (
              <OperationalEmptyState
                icon={<ClipboardList />}
                title="Brak incydentów w zakresie"
                description="Nie ma otwartych ani zamkniętych spraw w wybranych datach."
              />
            ) : null}
            {(exceptionsQuery.data?.byReason.length ?? 0) > 0 ? (
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={exceptionsQuery.data?.byReason ?? []}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="reason" hide />
                  <YAxis allowDecimals={false} />
                  <Tooltip />
                  <Bar dataKey="count" fill="var(--color-chart-3)" name="Liczba" radius={4} />
                </BarChart>
              </ResponsiveContainer>
            ) : null}
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
