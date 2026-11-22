import { Link } from '@tanstack/react-router'
import { useQuery } from '@tanstack/react-query'
import {
  AlertTriangle,
  ArrowRight,
  PackageCheck,
  ShoppingCart,
} from 'lucide-react'
import StatisticsCard from '@/components/shadcn-studio/blocks/statistics-card-01'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Progress } from '@/components/ui/progress'
import { FeedListSkeleton, StatCardsSkeleton } from '@/components/skeletons'
import { fetchDashboardSummary } from '@/features/dashboard/api'
import { formatDateTime, formatMoney } from '@/lib/format'
import { statusTone } from '@/lib/status'
import { cn } from '@/lib/utils'

export function DashboardPage() {
  const summaryQuery = useQuery({
    queryKey: ['dashboard', 'summary'],
    queryFn: fetchDashboardSummary,
    refetchInterval: 60_000,
  })

  const summary = summaryQuery.data
  const pendingRatio =
    summary && summary.orderCount > 0
      ? Math.round((summary.pendingOrderCount / summary.orderCount) * 100)
      : 0

  return (
    <div className="flex min-h-0 flex-1 flex-col gap-7">
      <section className="pf-enter flex flex-wrap items-end justify-between gap-4 border-b border-border/80 pb-5">
        <div className="space-y-2">
          <h1 className="font-heading text-[clamp(2rem,4vw,2.75rem)] leading-none font-bold tracking-wide">
            Dziś na hali
          </h1>
          <p className="text-muted-foreground max-w-md text-sm leading-relaxed">
            Szybki podgląd pracy: co czeka, co poszło, kto ostatnio zamówił.
          </p>
        </div>
        <div className="flex flex-wrap gap-2">
            <Button asChild>
              <Link to="/orders">
                Nowe zamówienie
                <ArrowRight className="size-4" />
              </Link>
            </Button>
            <Button asChild variant="outline">
              <Link to="/packing">Spakuj</Link>
            </Button>
        </div>
      </section>

      {summaryQuery.isLoading ? (
        <StatCardsSkeleton count={3} className="pf-enter pf-enter-delay-1" />
      ) : (
        <section className="pf-enter pf-enter-delay-1 grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
          <StatisticsCard
            icon={<ShoppingCart />}
            value={summary ? String(summary.orderCount) : '—'}
            title="Zamówienia"
            changePercentage={`${summary?.pendingOrderCount ?? 0} w toku`}
            changeLabel={`· ${formatMoney(summary?.orderValueTotal ?? 0)}`}
            trend="neutral"
            footer={
              <div className="mt-1 space-y-1.5">
                <div className="text-muted-foreground flex justify-between text-[11px]">
                  <span>Udział w toku</span>
                  <span className="tabular-nums">{pendingRatio}%</span>
                </div>
                <Progress value={pendingRatio} className="h-1 rounded-none" />
              </div>
            }
          />
          <StatisticsCard
            icon={<PackageCheck />}
            value={summary ? String(summary.pendingOrderCount) : '—'}
            title="Do realizacji"
            changePercentage={`${pendingRatio}%`}
            changeLabel="puli zamówień"
            trend={pendingRatio >= 40 ? 'up' : 'neutral'}
          />
          <StatisticsCard
            icon={<ShoppingCart />}
            value={summary ? String(summary.activeCustomerCount) : '—'}
            title="Aktywni klienci"
            changePercentage={`${summary?.customerCount ?? 0} łącznie`}
            changeLabel="w kartotece"
            trend="up"
          />
        </section>
      )}

      {summaryQuery.isError ? (
        <Alert variant="destructive">
          <AlertTriangle />
          <AlertTitle>Nie udało się pobrać pulpitu</AlertTitle>
          <AlertDescription>
            {summaryQuery.error instanceof Error
              ? summaryQuery.error.message
              : 'Nieznany błąd.'}
          </AlertDescription>
        </Alert>
      ) : null}

      <section className="grid gap-5 xl:grid-cols-[minmax(0,1.4fr)_minmax(0,0.6fr)]">
        <Card className="gap-0 py-0">
          <CardHeader className="flex-row items-end justify-between gap-3 border-b px-4 py-3 [.border-b]:pb-3">
            <div>
              <CardTitle>Ostatnie zamówienia</CardTitle>
              <p className="text-muted-foreground text-xs">Od najnowszych</p>
            </div>
            <Button asChild variant="ghost" size="sm" className="text-primary">
              <Link to="/orders">Wszystkie</Link>
            </Button>
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {summaryQuery.isLoading ? <FeedListSkeleton rows={5} /> : null}
            {!summaryQuery.isLoading ? (
              <ul className="divide-border divide-y">
                {(summary?.recentOrders ?? []).map((order) => {
                  const tone = statusTone(order.status)
                  return (
                    <li
                      key={order.id}
                      className="hover:bg-muted/40 flex flex-wrap items-center justify-between gap-3 px-4 py-3 transition-colors"
                    >
                      <div className="flex min-w-0 items-center gap-3">
                        <span
                          className={cn(
                            'pf-status-dot',
                            tone === 'ok' && 'bg-[var(--pf-signal)]',
                            tone === 'bad' && 'bg-destructive',
                            tone === 'warn' && 'bg-[var(--pf-warn)]',
                            tone === 'neutral' && 'bg-border',
                          )}
                        />
                        <div className="min-w-0">
                          <p className="truncate text-sm font-medium tabular-nums">
                            {order.orderNumber}
                          </p>
                          <p className="text-muted-foreground truncate text-xs">
                            {order.customerName} · {formatDateTime(order.orderedAtUtc)}
                          </p>
                        </div>
                      </div>
                      <div className="flex shrink-0 items-center gap-3">
                        <StatusBadge status={order.status} />
                        <span className="min-w-[5.5rem] text-right text-sm font-semibold tabular-nums">
                          {formatMoney(order.totalAmount)}
                        </span>
                      </div>
                    </li>
                  )
                })}
              </ul>
            ) : null}
            {summary && summary.recentOrders.length === 0 ? (
              <p className="text-muted-foreground p-6 text-sm">Brak zamówień.</p>
            ) : null}
          </CardContent>
        </Card>

        <Card className="gap-0 py-0">
          <CardHeader className="flex-row items-end justify-between gap-3 border-b px-4 py-3 [.border-b]:pb-3">
            <div>
              <CardTitle>Klienci</CardTitle>
              <p className="text-muted-foreground text-xs">Ostatnio dodani</p>
            </div>
            <Button asChild variant="ghost" size="sm" className="text-primary">
              <Link to="/customers">Lista</Link>
            </Button>
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {summaryQuery.isLoading ? <FeedListSkeleton rows={4} /> : null}
            {!summaryQuery.isLoading ? (
              <ul className="divide-border divide-y">
                {(summary?.recentCustomers ?? []).map((customer) => (
                  <li key={customer.id} className="flex items-center justify-between gap-2 px-4 py-3">
                    <div className="min-w-0">
                      <p className="truncate text-sm font-medium">{customer.name}</p>
                      <p className="text-muted-foreground text-[11px] tabular-nums">
                        {customer.code}
                      </p>
                    </div>
                    <span className="text-muted-foreground text-xs">
                      {customer.isActive ? 'Aktywny' : 'Nieaktywny'}
                    </span>
                  </li>
                ))}
              </ul>
            ) : null}
            {summary && summary.recentCustomers.length === 0 ? (
              <p className="text-muted-foreground p-6 text-sm">Brak klientów.</p>
            ) : null}
          </CardContent>
        </Card>
      </section>
    </div>
  )
}
