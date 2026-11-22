import { Link } from '@tanstack/react-router'
import { useQuery } from '@tanstack/react-query'
import { AlertTriangle, ArrowRight } from 'lucide-react'
import { EntityLink } from '@/components/EntityLink'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Separator } from '@/components/ui/separator'
import { FeedListSkeleton } from '@/components/skeletons'
import { fetchDashboardSummary } from '@/features/dashboard/api'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { isApiProblemError } from '@/lib/api/errors'
import { formatDateTime, formatMoney } from '@/lib/format'

export function DashboardPage() {
  const { hasPermission } = useSession()
  const canCreateOrder = hasPermission(Permissions.OrdersCreate)
  const canPack = hasPermission(Permissions.PackagesPack)

  const summaryQuery = useQuery({
    queryKey: ['dashboard', 'summary'],
    queryFn: fetchDashboardSummary,
    refetchInterval: 60_000,
  })

  const summary = summaryQuery.data

  return (
    <div className="flex min-h-0 flex-1 flex-col gap-5">
      <PageHeader
        title="Pulpit"
        description={
          summaryQuery.isSuccess
            ? `${summary!.pendingOrderCount} zamówień w toku · ${formatMoney(summary!.orderValueTotal)} łącznie`
            : undefined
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
            <Button
              type="button"
              size="sm"
              variant="outline"
              onClick={() => void summaryQuery.refetch()}
            >
              Ponów
            </Button>
          </AlertDescription>
        </Alert>
      ) : null}

      {summaryQuery.isSuccess ? (
        <p className="text-muted-foreground text-sm tabular-nums">
          Zamówienia: {summary!.orderCount}
          <span className="text-border mx-2">·</span>
          W toku: {summary!.pendingOrderCount}
          <span className="text-border mx-2">·</span>
          Klienci aktywni: {summary!.activeCustomerCount}/{summary!.customerCount}
        </p>
      ) : null}

      <section className="grid min-h-0 flex-1 gap-6 xl:grid-cols-[minmax(0,1.5fr)_minmax(14rem,0.55fr)]">
        <div className="min-w-0">
          <div className="mb-2 flex items-end justify-between gap-2">
            <h2 className="text-sm font-medium">Ostatnie zamówienia</h2>
            <Button asChild variant="ghost" size="sm">
              <Link to="/orders">Wszystkie</Link>
            </Button>
          </div>
          <Separator />
          {summaryQuery.isLoading ? <FeedListSkeleton rows={5} /> : null}
          {summaryQuery.isSuccess && summary!.recentOrders.length === 0 ? (
            <p className="text-muted-foreground py-6 text-sm">Brak zamówień.</p>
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
        </div>

        <aside className="min-w-0">
          <div className="mb-2 flex items-end justify-between gap-2">
            <h2 className="text-muted-foreground text-sm font-medium">Ostatni klienci</h2>
            <Button asChild variant="ghost" size="sm">
              <Link to="/customers">Lista</Link>
            </Button>
          </div>
          <Separator />
          {summaryQuery.isLoading ? <FeedListSkeleton rows={4} /> : null}
          {summaryQuery.isSuccess && summary!.recentCustomers.length === 0 ? (
            <p className="text-muted-foreground py-6 text-sm">Brak klientów.</p>
          ) : null}
          {summaryQuery.isSuccess ? (
            <ul className="divide-border divide-y">
              {summary!.recentCustomers.map((customer) => (
                <li key={customer.id} className="flex items-center justify-between gap-2 py-2.5">
                  <div className="min-w-0">
                    <p className="truncate text-sm font-medium">{customer.name}</p>
                    <p className="text-muted-foreground text-xs tabular-nums">{customer.code}</p>
                  </div>
                  <span className="text-muted-foreground text-xs">
                    {customer.isActive ? 'Aktywny' : 'Nieaktywny'}
                  </span>
                </li>
              ))}
            </ul>
          ) : null}
        </aside>
      </section>
    </div>
  )
}
