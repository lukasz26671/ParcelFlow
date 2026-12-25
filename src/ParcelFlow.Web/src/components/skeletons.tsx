import { Skeleton } from '@/components/ui/skeleton'
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table'
import { Card, CardContent, CardHeader } from '@/components/ui/card'
import { cn } from '@/lib/utils'

function Bone({ className, ...props }: React.ComponentProps<typeof Skeleton>) {
  return <Skeleton className={cn('rounded-md', className)} {...props} />
}

/** Table header + N body rows matching list pages. */
export function TableListSkeleton({
  rows = 6,
  columns = 5,
  variant,
  className,
}: {
  rows?: number
  columns?: number
  variant?: 'orders' | 'customers' | 'products' | 'packages' | 'shipments' | 'exceptions' | 'packing-report' | 'sorting-report'
  className?: string
}) {
  const shape = variant ? {
    orders: ['number', 'wide', 'badge', 'date', 'money', 'action'],
    customers: ['stacked', 'code', 'city', 'badge', 'number', 'action'],
    products: ['stacked', 'tags', 'money', 'badge', 'action'],
    packages: ['number', 'wide', 'name', 'badge', 'date', 'action'],
    shipments: ['number', 'number', 'name', 'badge', 'action'],
    exceptions: ['number', 'wide', 'badge', 'date', 'action'],
    'packing-report': ['name', 'name', 'progress', 'number', 'number'],
    'sorting-report': ['name', 'badge'],
  }[variant] : null
  const widths: Record<string, string> = { stacked: 'w-24', number: 'w-28', wide: 'w-40', name: 'w-32', code: 'w-20', city: 'w-24', date: 'w-32', money: 'w-24', badge: 'w-16', action: 'w-5', tags: 'w-24', progress: 'w-full' }
  const count = shape?.length ?? columns
  return (
    <div className={cn('w-full', className)} aria-hidden>
      <Table>
        <TableHeader>
          <TableRow>
        {Array.from({ length: count }).map((_, i) => (
              <TableHead key={`h-${i}`} className="px-4"><Bone className={cn('h-3', shape ? widths[shape[i]] : i === 0 ? 'w-24' : i === count - 1 ? 'w-16' : 'w-20')} /></TableHead>
        ))}
          </TableRow>
        </TableHeader>
        <TableBody>
        {Array.from({ length: rows }).map((_, row) => (
            <TableRow key={row}>
            {Array.from({ length: count }).map((_, col) => (
                <TableCell key={col} className="px-4">{shape?.[col] === 'badge' ? <Bone className="h-5 w-16 rounded-full" /> : shape?.[col] === 'action' ? <Bone className="size-5 rounded-full" /> : shape?.[col] === 'tags' ? <span className="flex gap-1"><Bone className="h-5 w-12 rounded-full" /><Bone className="h-5 w-14 rounded-full" /></span> : shape?.[col] === 'stacked' ? <span className="grid gap-1.5"><Bone className="h-4 w-36" /><Bone className="h-3 w-24" /></span> : shape?.[col] === 'progress' ? <Bone className="h-1.5 w-full" /> : <Bone className={cn('h-4', shape ? widths[shape[col]] : col === 0 ? 'w-28' : col === 1 ? 'w-36' : col === count - 1 ? 'w-16' : 'w-20')} />}</TableCell>
            ))}
            </TableRow>
        ))}
        </TableBody>
      </Table>
    </div>
  )
}

/** Side panel: title, badge, field grid, optional table block. */
export function DetailPanelSkeleton({ className, variant = 'generic' }: { className?: string; variant?: 'generic' | 'order' | 'packing-order' | 'customer' | 'product' | 'package' | 'shipment' | 'exception' }) {
  if (variant === 'customer' || variant === 'product') {
    return (
      <div className={cn('grid gap-4', className)} aria-hidden>
        <div className="flex items-start justify-between gap-3">
          <div className="grid gap-2">
            <Bone className="h-6 w-44" />
            <div className="flex items-center gap-2"><Bone className="h-4 w-16" /><Bone className="h-5 w-16 rounded-full" /></div>
          </div>
          <Bone className="h-7 w-16" />
        </div>
        {variant === 'product' ? <Bone className="h-24 w-full rounded-xl" /> : null}
        {Array.from({ length: variant === 'customer' ? 3 : 2 }).map((_, section) => (
          <div key={section} className="border-border grid gap-2.5 border-t pt-3">
            <Bone className="h-4 w-24" />
            {Array.from({ length: 3 }).map((_, row) => (
              <div key={row} className="grid grid-cols-[8rem_minmax(0,1fr)] gap-3">
                <Bone className="h-4 w-20" />
                <Bone className="h-4 w-36 max-w-full" />
              </div>
            ))}
          </div>
        ))}
      </div>
    )
  }
  if (variant === 'shipment') {
    return <div className={cn('grid gap-4 text-sm', className)} aria-hidden><div className="grid gap-2"><Bone className="h-7 w-40"/><div className="flex gap-2"><Bone className="h-5 w-16 rounded-full"/><Bone className="h-3 w-44"/></div></div><div className="grid gap-3 sm:grid-cols-2">{Array.from({ length: 3 }).map((_, i) => <div key={i} className="grid gap-1.5"><Bone className="h-3 w-16"/><Bone className="h-4 w-28"/></div>)}</div><div className="grid gap-2"><Bone className="h-3 w-28"/>{Array.from({ length: 3 }).map((_, i) => <div key={i} className="grid gap-2 rounded-sm border p-3"><div className="flex justify-between"><Bone className="h-4 w-28"/><Bone className="h-3 w-28"/></div><Bone className="h-3 w-40"/></div>)}</div></div>
  }
  if (variant === 'exception') {
    return <div className={cn('grid gap-4 text-sm', className)} aria-hidden><div className="grid gap-2"><Bone className="h-7 w-40"/><div className="flex gap-2"><Bone className="h-5 w-16 rounded-full"/><Bone className="h-3 w-40"/></div></div><div className="grid gap-1.5"><Bone className="h-3 w-16"/><Bone className="h-4 w-full"/><Bone className="h-3 w-3/4"/></div><div className="grid gap-3 sm:grid-cols-2">{Array.from({ length: 4 }).map((_, i) => <div key={i} className="grid gap-1.5"><Bone className="h-3 w-20"/><Bone className="h-4 w-32"/></div>)}</div><FeedListSkeleton rows={3}/></div>
  }
  if (variant === 'packing-order') {
    return (
      <div className={cn('grid gap-4', className)} aria-hidden>
        <div className="grid gap-1.5">
          <div className="flex items-center gap-2"><Bone className="h-3 w-24" /><Bone className="h-6 w-36" /><Bone className="h-5 w-20 rounded-full" /></div>
          <Bone className="h-3 w-56 max-w-full" />
        </div>
        <div className="overflow-hidden rounded-xl border">
          <div className="grid grid-cols-[minmax(0,1fr)_4rem_5rem] gap-3 bg-muted/40 px-3 py-2"><Bone className="h-3 w-20" /><Bone className="h-3 w-10" /><Bone className="h-3 w-12" /></div>
          {Array.from({ length: 4 }).map((_, i) => <div key={i} className="grid grid-cols-[minmax(0,1fr)_4rem_5rem] items-center gap-3 border-t px-3 py-3"><div className="grid gap-1.5"><Bone className="h-4 w-36 max-w-full" /><Bone className="h-3 w-24" /></div><Bone className="h-4 w-8" /><Bone className="h-4 w-12" /></div>)}
        </div>
      </div>
    )
  }
  return (
    <div className={cn('grid gap-4', className)} aria-hidden>
      <div className="flex items-center gap-2">
        <Bone className="h-7 w-40" />
        <Bone className="h-5 w-20 rounded-full" />
      </div>
      <div className="grid gap-3 sm:grid-cols-2">
        {Array.from({ length: variant === 'order' ? 2 : 5 }).map((_, i) => (
          <div key={i} className="grid gap-1.5">
            <Bone className="h-3 w-14" />
            <Bone className="h-4 w-28" />
          </div>
        ))}
      </div>
      {(variant === 'generic' || variant === 'order' || variant === 'package') ? <div className="border-border overflow-hidden rounded-xl border">
        <div className="bg-muted/40 flex gap-3 px-3 py-2">
          <Bone className="h-3 w-20" />
          <Bone className="h-3 w-12" />
          <Bone className="ml-auto h-3 w-16" />
        </div>
        {Array.from({ length: 3 }).map((_, i) => (
          <div key={i} className="border-border flex gap-3 border-t px-3 py-2.5">
            <Bone className="h-4 w-32 flex-1" />
            <Bone className="h-4 w-10" />
            <Bone className="h-4 w-14" />
          </div>
        ))}
      </div> : null}
      {(variant === 'order' || variant === 'package') ? <FeedListSkeleton rows={3}/> : null}
      {variant === 'package' ? <Bone className="h-9 w-40"/> : null}
    </div>
  )
}

export function FeedListSkeleton({
  rows = 5,
  className,
}: {
  rows?: number
  className?: string
}) {
  return (
    <div className={cn('divide-border divide-y', className)} aria-hidden>
      {Array.from({ length: rows }).map((_, i) => (
        <div key={i} className="flex items-center justify-between gap-3 px-4 py-3">
          <div className="flex min-w-0 flex-1 items-center gap-3">
            <Bone className="size-2 shrink-0 rounded-full" />
            <div className="grid flex-1 gap-1.5">
              <Bone className="h-4 w-32" />
              <Bone className="h-3 w-48 max-w-full" />
            </div>
          </div>
          <div className="grid shrink-0 justify-items-end gap-1.5">
            <Bone className="h-5 w-16 rounded-full" />
            <Bone className="h-3 w-14" />
          </div>
        </div>
      ))}
    </div>
  )
}

export function RecentOrdersSkeleton({ rows = 5, className }: { rows?: number; className?: string }) {
  return <div className={cn('divide-border divide-y', className)} aria-hidden>{Array.from({ length: rows }).map((_, i) => <div key={i} className="flex flex-wrap items-center justify-between gap-3 py-3"><div className="grid min-w-0 gap-1.5"><Bone className="h-4 w-32"/><Bone className="h-3 w-48 max-w-full"/></div><div className="flex shrink-0 items-center gap-3"><Bone className="h-5 w-16 rounded-full"/><Bone className="h-4 w-20"/></div></div>)}</div>
}

export function RecentCustomersSkeleton({ rows = 3, className }: { rows?: number; className?: string }) {
  return <div className={cn('divide-border divide-y', className)} aria-hidden>{Array.from({ length: rows }).map((_, i) => <div key={i} className="flex items-center justify-between gap-2 py-2.5"><div className="grid min-w-0 gap-1.5"><Bone className="h-4 w-36 max-w-full"/><Bone className="h-3 w-28"/></div><Bone className="h-5 w-16 rounded-full"/></div>)}</div>
}

/** Button queue matching the compact selectable rows used at workstations. */
export function QueueListSkeleton({ rows = 5, withStatus = true, className }: { rows?: number; withStatus?: boolean; className?: string }) {
  return (
    <div className={cn('divide-border divide-y', className)} aria-hidden>
      {Array.from({ length: rows }).map((_, i) => (
        <div key={i} className="flex min-h-14 items-center gap-3 px-4 py-3.5">
          <div className="grid min-w-0 flex-1 gap-1.5">
            <Bone className="h-4 w-32 max-w-full" />
            <Bone className="h-3 w-24 max-w-full" />
          </div>
          {withStatus ? <Bone className="h-5 w-16 shrink-0 rounded-full" /> : null}
        </div>
      ))}
    </div>
  )
}

/** Simple status rows used by the dashboard conveyor summary. */
export function StatusRowsSkeleton({ rows = 3, className }: { rows?: number; className?: string }) {
  return (
    <div className={cn('grid gap-2', className)} aria-hidden>
      {Array.from({ length: rows }).map((_, i) => (
        <div key={i} className="flex min-h-10 items-center justify-between gap-3">
          <div className="grid min-w-0 flex-1 gap-1.5">
            <Bone className="h-4 w-40 max-w-full" />
            <Bone className="h-3 w-24" />
          </div>
          <Bone className="h-5 w-16 shrink-0 rounded-full" />
        </div>
      ))}
    </div>
  )
}

export function LineCardsSkeleton({ rows = 3, className }: { rows?: number; className?: string }) {
  return (
    <div className={cn('grid gap-3', className)} aria-hidden>
      {Array.from({ length: rows }).map((_, i) => <div key={i} className="border-border flex items-center justify-between gap-3 rounded-lg border px-3 py-2.5"><div className="grid min-w-0 flex-1 gap-1.5"><Bone className="h-4 w-40 max-w-full" /><Bone className="h-3 w-36 max-w-full" /></div><Bone className="h-5 w-16 rounded-full" /></div>)}
    </div>
  )
}

export function ButtonGridSkeleton({ count = 6, className }: { count?: number; className?: string }) {
  return (
    <div className={cn('grid grid-cols-2 gap-3 sm:grid-cols-3 xl:grid-cols-4', className)} aria-hidden>
      {Array.from({ length: count }).map((_, i) => (
        <div key={i} className="grid h-20 content-center justify-items-center gap-2 rounded-xl border p-3">
          <Bone className="h-5 w-12" />
          <Bone className="h-3 w-20 max-w-full" />
        </div>
      ))}
    </div>
  )
}

/** Full dashboard silhouette: same grid, card proportions, and row anatomy as DashboardPage. */
export function DashboardSkeleton({
  actionCount = 6,
  showReports = true,
  headerActions = 2,
}: {
  actionCount?: number
  showReports?: boolean
  headerActions?: number
}) {
  return (
    <div className="flex min-w-0 flex-1 flex-col gap-4" aria-hidden>
      <div className="flex flex-wrap items-center justify-between gap-3 border-b border-border/70 pb-3">
        <div className="grid min-w-0 gap-0.5"><Bone className="h-6 w-40" /><Bone className="h-5 w-56 max-w-full" /></div>
        {headerActions > 0 ? <div className="flex flex-wrap items-center gap-2">{Array.from({ length: headerActions }).map((_, i) => <Bone key={i} className={cn('h-8', i === 0 ? 'w-36' : 'w-24')} />)}</div> : null}
      </div>
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-6">
        {Array.from({ length: 6 }).map((_, i) => <div key={i} className="min-h-[5.5rem] rounded-xl border border-border bg-card px-4 py-3 shadow-sm"><Bone className="h-3 w-16" /><div className="mt-1.5 grid gap-2"><Bone className="h-7 w-20" /><Bone className="h-3 w-28" /></div></div>)}
      </div>
      {actionCount > 0 ? <div className="grid grid-cols-2 gap-4 sm:grid-cols-3 xl:grid-cols-6">
        {Array.from({ length: actionCount }).map((_, i) => <Bone key={i} className="h-12 rounded-lg" />)}
      </div> : null}
      {showReports ? <>
      <div className="grid items-stretch gap-4 xl:grid-cols-6">
        <Card className="xl:col-span-4"><CardHeader className="border-b"><Bone className="h-5 w-40" /><Bone className="h-6 w-24 rounded-full" /></CardHeader><CardContent className="grid h-72 grid-rows-[auto_1fr] gap-3 pt-4"><div className="flex flex-wrap gap-x-6 gap-y-1"><div className="flex items-center gap-2"><Bone className="size-2 rounded-full"/><Bone className="h-4 w-20"/><Bone className="h-6 w-8"/></div><div className="flex items-center gap-2"><Bone className="size-2 rounded-full"/><Bone className="h-4 w-14"/><Bone className="h-6 w-8"/></div></div><ChartSkeleton showLegend={false} /></CardContent></Card>
        <Card className="xl:col-span-2"><CardHeader className="border-b"><Bone className="h-5 w-36" /></CardHeader><CardContent className="h-72 pt-4"><ChartSkeleton kind="pie" /></CardContent></Card>
      </div>
      <div className="grid items-stretch gap-4 lg:grid-cols-3 xl:grid-cols-6">
        <Card size="sm" className="xl:col-span-2"><CardHeader className="border-b"><Bone className="h-5 w-40" /></CardHeader><CardContent className="grid gap-3 pt-3">{Array.from({ length: 4 }).map((_, i) => <div key={i} className="grid gap-1.5"><div className="flex justify-between"><Bone className="h-4 w-32" /><Bone className="h-4 w-8" /></div><Bone className="h-1.5 w-full" /></div>)}</CardContent></Card>
        <Card size="sm" className="xl:col-span-2"><CardHeader className="border-b"><Bone className="h-5 w-36" /></CardHeader><CardContent className="grid gap-3 pt-3"><StatusRowsSkeleton rows={3} /><Bone className="h-5 w-48 rounded-full" /></CardContent></Card>
        <Card size="sm" className="xl:col-span-2"><CardHeader className="border-b"><Bone className="h-5 w-32" /></CardHeader><CardContent className="grid gap-3 pt-4"><Bone className="h-4 w-full" /><Bone className="h-2 w-full" /><div className="flex flex-wrap gap-2"><Bone className="h-5 w-20 rounded-full" /><Bone className="h-5 w-20 rounded-full" /><Bone className="h-5 w-24 rounded-full" /></div></CardContent></Card>
      </div>
      </> : null}
      <div className="grid min-h-0 items-stretch gap-4 xl:grid-cols-6">
        <Card className="xl:col-span-4"><CardHeader className="border-b"><Bone className="h-5 w-36" /></CardHeader><CardContent><div className="divide-border divide-y">{Array.from({ length: 5 }).map((_, i) => <div key={i} className="flex flex-wrap items-center justify-between gap-3 py-3"><div className="grid gap-1.5"><Bone className="h-4 w-32" /><Bone className="h-3 w-48 max-w-full" /></div><div className="flex items-center gap-3"><Bone className="h-5 w-16 rounded-full" /><Bone className="h-4 w-20" /></div></div>)}</div></CardContent></Card>
        <Card className="xl:col-span-2"><CardHeader className="border-b"><Bone className="h-5 w-32" /></CardHeader><CardContent><div className="divide-border divide-y">{Array.from({ length: 4 }).map((_, i) => <div key={i} className="flex items-center justify-between gap-2 py-2.5"><div className="grid gap-1.5"><Bone className="h-4 w-36" /><Bone className="h-3 w-28" /></div><Bone className="h-5 w-16 rounded-full" /></div>)}</div></CardContent></Card>
        <Card className="xl:col-span-6"><CardHeader className="border-b"><Bone className="h-5 w-20" /></CardHeader><CardContent><div className="grid gap-4 sm:grid-cols-2">{Array.from({ length: 2 }).map((_, i) => <div key={i} className="grid gap-2"><Bone className="aspect-video w-full rounded-lg"/><Bone className="h-4 w-48 max-w-full"/></div>)}</div></CardContent></Card>
      </div>
    </div>
  )
}

export function ReportsPageSkeleton() {
  return (
    <div className="grid gap-6" aria-hidden>
      <div className="flex items-center justify-between gap-4 border-b pb-3"><div className="grid gap-2"><Bone className="h-7 w-48"/><Bone className="h-4 w-96 max-w-full"/></div><div className="flex gap-2"><Bone className="h-8 w-32"/><Bone className="h-8 w-36"/></div></div>
      <Card size="sm"><CardContent className="flex flex-wrap items-end gap-3 pt-4"><Bone className="h-10 w-40"/><Bone className="h-10 w-40"/><Bone className="h-8 w-16"/><Bone className="h-8 w-16"/><Bone className="h-8 w-16"/><Bone className="h-4 w-32"/></CardContent></Card>
      <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-6">{Array.from({ length: 6 }).map((_, i) => <Card key={i} size="sm"><CardContent className="grid gap-2 pt-4"><Bone className="h-3 w-16"/><Bone className="h-6 w-20"/><Bone className="h-3 w-28 max-w-full"/></CardContent></Card>)}</div>
      <Card><CardHeader className="border-b"><Bone className="h-5 w-40"/><Bone className="h-4 w-80 max-w-full"/></CardHeader><CardContent className="h-96"><ChartSkeleton/></CardContent></Card>
      <div className="flex gap-5 border-b pb-2">{Array.from({ length: 3 }).map((_, i) => <Bone key={i} className="h-8 w-24"/>)}</div>
      <Card><CardHeader className="border-b"><Bone className="h-5 w-44"/><Bone className="h-4 w-80 max-w-full"/></CardHeader><CardContent className="pt-4"><TableListSkeleton rows={4} columns={5} variant="packing-report"/></CardContent></Card>
    </div>
  )
}

/** Card with bordered blocks (sortownia lines). */
export function BlockCardsSkeleton({
  count = 2,
  className,
}: {
  count?: number
  className?: string
}) {
  return (
    <div className={cn('grid gap-3', className)} aria-hidden>
      {Array.from({ length: count }).map((_, i) => (
        <div key={i} className="border-border grid gap-3 rounded-xl border p-3">
          <div className="flex items-center justify-between gap-2">
            <div className="grid gap-1.5">
              <Bone className="h-4 w-40" />
              <Bone className="h-3 w-24" />
            </div>
            <Bone className="h-5 w-20 rounded-full" />
          </div>
          <div className="flex flex-wrap gap-2">
            <Bone className="h-7 w-20" />
            <Bone className="h-7 w-20" />
            <Bone className="h-7 w-16" />
            <Bone className="h-7 w-16" />
          </div>
        </div>
      ))}
    </div>
  )
}

/** Chart / report panel placeholder. */
export function ChartSkeleton({ className, kind = 'area', showLegend = true }: { className?: string; kind?: 'area' | 'pie' | 'bars'; showLegend?: boolean }) {
  if (kind === 'pie') {
    return <div className={cn('grid h-full min-h-48 grid-rows-[1fr_auto] gap-2 p-1', className)} aria-hidden><div className="relative grid min-h-0 place-items-center"><Bone className="aspect-square h-[min(70%,12rem)] rounded-full border-[1.25rem] border-muted/80 bg-transparent"/><Bone className="absolute h-[min(38%,6rem)] aspect-square rounded-full"/></div><div className="flex flex-wrap justify-center gap-x-4 gap-y-1"><Bone className="h-3 w-20"/><Bone className="h-3 w-24"/></div></div>
  }
  return (
    <div className={cn('grid h-full min-h-48 gap-3 p-1', showLegend ? 'grid-rows-[auto_minmax(0,1fr)]' : 'grid-rows-[minmax(0,1fr)]', className)} aria-hidden>
      {showLegend ? <div className="flex flex-wrap gap-x-6 gap-y-1">
        <div className="flex items-center gap-2"><Bone className="size-2 rounded-full"/><Bone className="h-4 w-20"/><Bone className="h-5 w-7"/></div>
        <div className="flex items-center gap-2"><Bone className="size-2 rounded-full"/><Bone className="h-4 w-14"/><Bone className="h-5 w-7"/></div>
      </div> : null}
      <div className="relative flex flex-1 items-end gap-2 border-b border-l border-border/70 pt-2">
        {kind === 'area' ? (
          <svg className="h-full w-full" viewBox="0 0 400 180" preserveAspectRatio="none">
            <path d="M0 36H400 M0 72H400 M0 108H400 M0 144H400" fill="none" stroke="currentColor" strokeDasharray="3 4" strokeWidth="1" className="text-border" />
            <path d="M0 148 C35 128 45 110 80 120 S130 145 165 94 S220 84 250 102 S310 44 340 66 S380 30 400 38 V180 H0Z" fill="currentColor" className="text-muted/60" />
            <path d="M0 148 C35 128 45 110 80 120 S130 145 165 94 S220 84 250 102 S310 44 340 66 S380 30 400 38" fill="none" stroke="currentColor" strokeWidth="3" className="text-muted-foreground/30" />
          </svg>
        ) : [40, 65, 45, 80, 55, 70, 50, 75].map((h, i) => (
          <Bone key={i} className="w-full rounded-t-md rounded-b-sm" style={{ height: `${h}%` }} />
        ))}
      </div>
    </div>
  )
}

/** Compact inline status (system health). */
export function InlineStatusSkeleton({ className }: { className?: string }) {
  return (
    <div className={cn('flex items-center gap-2', className)} aria-hidden>
      <Bone className="size-2 rounded-full" />
      <Bone className="h-4 w-20" />
    </div>
  )
}

/** Sectioned dialog form: matches FormSection layout while a record loads. */
export function FormSkeleton({ sections = 3 }: { sections?: number }) {
  return (
    <div className="divide-border divide-y" aria-hidden>
      {Array.from({ length: sections }).map((_, section) => (
        <div key={section} className="grid gap-3 py-4 first:pt-0 last:pb-0 sm:grid-cols-[8rem_minmax(0,1fr)] sm:gap-4">
          <Bone className="h-4 w-20" />
          <div className="grid gap-3">
            {Array.from({ length: 2 }).map((_, row) => (
              <div key={row} className="grid gap-3 sm:grid-cols-2">
                {Array.from({ length: 2 }).map((_, field) => (
                  <div key={field} className="grid gap-2"><Bone className="h-4 w-20" /><Bone className="h-8 w-full" /></div>
                ))}
              </div>
            ))}
          </div>
        </div>
      ))}
    </div>
  )
}