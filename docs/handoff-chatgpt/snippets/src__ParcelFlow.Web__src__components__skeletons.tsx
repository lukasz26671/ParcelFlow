import { Skeleton } from '@/components/ui/skeleton'
import { cn } from '@/lib/utils'

function Bone({ className, ...props }: React.ComponentProps<typeof Skeleton>) {
  return <Skeleton className={cn('rounded-md', className)} {...props} />
}

/** Table header + N body rows matching list pages. */
export function TableListSkeleton({
  rows = 6,
  columns = 5,
  className,
}: {
  rows?: number
  columns?: number
  className?: string
}) {
  return (
    <div className={cn('w-full', className)} aria-hidden>
      <div className="border-border/70 flex items-center gap-3 border-b px-4 py-3">
        {Array.from({ length: columns }).map((_, i) => (
          <Bone
            key={`h-${i}`}
            className={cn('h-3', i === columns - 1 ? 'ml-auto w-16' : 'w-20', i === 0 && 'w-24')}
          />
        ))}
      </div>
      <div className="divide-border/70 divide-y">
        {Array.from({ length: rows }).map((_, row) => (
          <div key={row} className="flex items-center gap-3 px-4 py-3.5">
            {Array.from({ length: columns }).map((_, col) => (
              <Bone
                key={col}
                className={cn(
                  'h-4',
                  col === 0 && 'w-28',
                  col === 1 && 'w-36 flex-1',
                  col === 2 && 'w-20',
                  col === 3 && 'w-24',
                  col === columns - 1 && col > 0 && 'ml-auto w-16',
                  col > 3 && col < columns - 1 && 'w-20',
                )}
              />
            ))}
          </div>
        ))}
      </div>
    </div>
  )
}

/** Side panel: title, badge, field grid, optional table block. */
export function DetailPanelSkeleton({ className }: { className?: string }) {
  return (
    <div className={cn('grid gap-4', className)} aria-hidden>
      <div className="flex items-center gap-2">
        <Bone className="h-7 w-40" />
        <Bone className="h-5 w-20 rounded-full" />
      </div>
      <div className="grid gap-3 sm:grid-cols-2">
        {Array.from({ length: 4 }).map((_, i) => (
          <div key={i} className="grid gap-1.5">
            <Bone className="h-3 w-14" />
            <Bone className="h-4 w-28" />
          </div>
        ))}
      </div>
      <div className="border-border overflow-hidden rounded-xl border">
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
      </div>
    </div>
  )
}

/** Dashboard / KPI tiles. */
export function StatCardsSkeleton({
  count = 3,
  className,
}: {
  count?: number
  className?: string
}) {
  return (
    <div className={cn('grid gap-3 sm:grid-cols-2 xl:grid-cols-3', className)} aria-hidden>
      {Array.from({ length: count }).map((_, i) => (
        <div key={i} className="border-border rounded-xl border bg-card p-4 shadow-sm">
          <div className="flex items-start justify-between gap-3">
            <Bone className="size-9 rounded-lg" />
            <Bone className="h-3 w-16" />
          </div>
          <Bone className="mt-4 h-8 w-20" />
          <Bone className="mt-2 h-3 w-28" />
          <Bone className="mt-4 h-1 w-full rounded-none" />
        </div>
      ))}
    </div>
  )
}

/** Stacked list rows (orders feed, audit, conveyor lines). */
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
export function ChartSkeleton({ className }: { className?: string }) {
  return (
    <div className={cn('grid h-full min-h-48 gap-3 p-1', className)} aria-hidden>
      <div className="flex items-end gap-2">
        <Bone className="h-3 w-16" />
        <Bone className="ml-auto h-3 w-12" />
      </div>
      <div className="flex flex-1 items-end gap-2 pt-2">
        {[40, 65, 45, 80, 55, 70, 50, 75].map((h, i) => (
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
