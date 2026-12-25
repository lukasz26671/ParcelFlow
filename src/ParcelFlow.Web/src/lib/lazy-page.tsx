import { lazy, Suspense, type ComponentType } from 'react'
import { DashboardSkeleton, DetailPanelSkeleton, FeedListSkeleton, QueueListSkeleton, ReportsPageSkeleton, TableListSkeleton } from '@/components/skeletons'
import { Skeleton } from '@/components/ui/skeleton'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'

type FallbackKind = 'table' | 'record-orders' | 'record-customers' | 'record-products' | 'record-packages' | 'record-shipments' | 'record-exceptions' | 'dashboard' | 'packing' | 'shipping' | 'sorting' | 'reports'

function RouteFallback({ kind }: { kind: FallbackKind }) {
  const { hasPermission } = useSession()
  const dashboardActions = [
    Permissions.OrdersRead,
    Permissions.PackagesPack,
    Permissions.ShipmentsRead,
    Permissions.IncidentsRead,
    Permissions.OrdersRead,
    Permissions.OrdersRead,
  ].filter((permission) => hasPermission(permission)).length
  const recordVariant = kind.startsWith('record-')
    ? ({
        'record-orders': 'order',
        'record-customers': 'customer',
        'record-products': 'product',
        'record-packages': 'package',
        'record-shipments': 'shipment',
        'record-exceptions': 'exception',
      } as const)[kind as Exclude<FallbackKind, 'table' | 'dashboard' | 'packing' | 'shipping' | 'sorting' | 'reports'>]
    : undefined
  return (
    <div aria-busy="true" aria-label="Ładowanie widoku">
      {kind === 'dashboard' ? <DashboardSkeleton actionCount={dashboardActions} showReports={hasPermission(Permissions.ReportsRead)} headerActions={(hasPermission(Permissions.OrdersCreate) ? 1 : 0) + (hasPermission(Permissions.PackagesPack) ? 1 : 0)} /> : null}
      {kind.startsWith('record-') ? <div className="grid gap-5"><div className="flex flex-wrap items-center justify-between gap-3 border-b border-border/70 pb-3"><div className="grid min-w-0 gap-0.5"><Skeleton className="h-6 w-36" /><Skeleton className="h-5 w-72 max-w-full" /></div><Skeleton className="h-9 w-36" /></div><div className="grid gap-5 xl:grid-cols-[minmax(0,1.2fr)_minmax(17rem,0.8fr)]"><div className="overflow-hidden rounded-xl border"><div className="grid gap-3 border-b p-4"><Skeleton className="h-9 w-full"/><div className="flex flex-wrap gap-3">{Array.from({ length: 5 }).map((_, i) => <Skeleton key={i} className="h-7 w-16 rounded-full" />)}</div></div><TableListSkeleton rows={20} columns={kind === 'record-shipments' || kind === 'record-exceptions' ? 5 : 6} variant={kind.slice(7) as 'orders' | 'customers' | 'products' | 'packages' | 'shipments' | 'exceptions'} /><div className="flex justify-between border-t px-4 py-3"><Skeleton className="h-4 w-24"/><Skeleton className="h-8 w-40"/></div></div><div className="rounded-xl border p-4">{kind === 'record-customers' || kind === 'record-products' ? <div className="grid justify-items-center gap-2 py-6"><Skeleton className="size-10 rounded-xl"/><Skeleton className="h-5 w-32"/><Skeleton className="h-4 w-44 max-w-full"/></div> : <DetailPanelSkeleton variant={recordVariant} />}</div></div></div> : null}
      {kind === 'packing' ? <div className="grid content-start gap-5"><div className="grid gap-2"><Skeleton className="h-4 w-44"/><Skeleton className="h-12 w-full"/></div><div className="grid gap-5 lg:grid-cols-[minmax(14rem,0.7fr)_minmax(0,1.3fr)] xl:grid-cols-[minmax(14rem,0.9fr)_minmax(0,1.3fr)_minmax(16rem,1fr)]"><section className="overflow-hidden rounded-xl border"><header className="grid gap-2 border-b px-4 py-3"><Skeleton className="h-5 w-24"/><Skeleton className="h-3 w-36"/></header><QueueListSkeleton rows={6}/></section><section className="rounded-xl border"><header className="grid gap-2 border-b px-4 py-3"><Skeleton className="h-5 w-28"/><Skeleton className="h-3 w-48"/></header><div className="grid gap-4 p-4"><Skeleton className="h-14 w-full"/><TableListSkeleton rows={3} columns={3}/></div></section><section className="rounded-xl border lg:col-span-2 xl:col-span-1"><header className="grid gap-2 border-b px-4 py-3"><Skeleton className="h-5 w-24"/><Skeleton className="h-3 w-48"/></header><div className="grid gap-4 p-4"><div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-1">{Array.from({ length: 4 }).map((_, i) => <div key={i} className="grid gap-2"><Skeleton className="h-3 w-24"/><Skeleton className="h-11 w-full"/></div>)}</div><Skeleton className="h-12 w-full sm:col-span-2 xl:col-span-1"/></div></section></div></div> : null}
      {kind === 'shipping' ? <div className="grid gap-4"><Skeleton className="h-12 w-full max-w-2xl"/><div className="grid gap-4 xl:grid-cols-[minmax(14rem,0.9fr)_minmax(0,1.2fr)_minmax(14rem,0.9fr)]"><section className="overflow-hidden rounded-xl border"><header className="grid gap-2 border-b px-4 py-3"><Skeleton className="h-5 w-24"/><Skeleton className="h-3 w-44"/></header><QueueListSkeleton rows={5} withStatus={false}/></section><section className="rounded-xl border"><header className="grid gap-2 border-b px-4 py-3"><Skeleton className="h-5 w-36"/><Skeleton className="h-3 w-full"/></header><div className="grid gap-4 p-4">{Array.from({ length: 3 }).map((_, i) => <div key={i} className="grid gap-2"><Skeleton className="h-3 w-24"/><Skeleton className="h-10 w-full"/></div>)}<Skeleton className="h-12 w-full"/></div></section><section className="overflow-hidden rounded-xl border"><header className="grid gap-2 border-b px-4 py-3"><Skeleton className="h-5 w-32"/><Skeleton className="h-3 w-24"/></header><QueueListSkeleton rows={4} withStatus={false}/></section></div></div> : null}
      {kind === 'sorting' ? <div className="grid gap-4"><div className="grid gap-3 lg:grid-cols-[minmax(0,1fr)_auto] lg:items-end"><div className="grid gap-2"><Skeleton className="h-4 w-64"/><Skeleton className="h-14 w-full"/></div><div className="flex gap-2 lg:pb-2"><Skeleton className="h-8 w-32 rounded-full"/><Skeleton className="h-8 w-28 rounded-full"/></div></div><div className="grid items-start gap-4 lg:grid-cols-[minmax(17rem,22rem)_minmax(0,1fr)]"><section className="overflow-hidden rounded-xl border"><header className="grid gap-1 border-b px-4 py-3"><Skeleton className="h-5 w-32"/><Skeleton className="h-4 w-48"/></header><div className="max-h-[32rem]"><QueueListSkeleton rows={6}/></div></section><div className="grid min-w-0 content-start gap-4"><section className="grid gap-4 rounded-xl border p-4"><header className="grid gap-1 border-b pb-3"><Skeleton className="h-5 w-32"/><Skeleton className="h-4 w-64 max-w-full"/></header><Skeleton className="h-20 w-full rounded-xl"/><div className="grid grid-cols-2 gap-3 sm:grid-cols-3 xl:grid-cols-4">{Array.from({ length: 6 }).map((_, i) => <div key={i} className="grid h-20 content-center justify-items-center gap-2 rounded-xl border"><Skeleton className="h-5 w-12"/><Skeleton className="h-3 w-20 max-w-full"/></div>)}</div><Skeleton className="h-14 w-full"/></section><div className="grid items-start gap-4 xl:grid-cols-2"><section className="grid content-start gap-3 rounded-xl border p-4"><header className="grid gap-1 border-b pb-3"><Skeleton className="h-5 w-36"/><Skeleton className="h-4 w-64 max-w-full"/></header><FeedListSkeleton rows={2}/></section><section className="grid content-start gap-3 rounded-xl border p-4"><header className="grid gap-1 border-b pb-3"><Skeleton className="h-5 w-32"/><Skeleton className="h-4 w-40"/></header><div className="grid gap-3">{Array.from({ length: 2 }).map((_, i) => <div key={i} className="grid gap-2 rounded-xl border p-3"><div className="flex justify-between"><Skeleton className="h-4 w-32"/><Skeleton className="h-5 w-16 rounded-full"/></div><div className="grid grid-cols-2 gap-2 sm:grid-cols-4 xl:grid-cols-2">{Array.from({ length: 4 }).map((__, j) => <Skeleton key={j} className="h-9 w-full"/>)}</div></div>)}</div></section></div></div></div></div> : null}
      {kind === 'reports' ? <ReportsPageSkeleton /> : null}
      {kind === 'table' ? <TableListSkeleton rows={8} columns={4} /> : null}
    </div>
  )
}

/** Dynamic import helper */
export function lazyPage(
  loader: () => Promise<Record<string, ComponentType<any>>>,
  exportName: string,
  fallback: FallbackKind = 'table',
) {
  const LazyComponent = lazy(async () => {
    const mod = await loader()
    const Component = mod[exportName]
    if (!Component) {
      throw new Error(`Brak eksportu "${exportName}" w lazy module.`)
    }
    return { default: Component }
  })

  return function LazyPage() {
    return (
      <Suspense fallback={<RouteFallback kind={fallback} />}>
        <LazyComponent />
      </Suspense>
    )
  }
}
