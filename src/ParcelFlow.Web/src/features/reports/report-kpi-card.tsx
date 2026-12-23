import { Skeleton } from '@/components/ui/skeleton'
import { cn } from '@/lib/utils'

type Tone = 'default' | 'ok' | 'warn' | 'bad'

export function ReportKpiCard({
  label,
  value,
  hint,
  tone = 'default',
  loading = false,
}: {
  label: string
  value: string
  hint?: string
  tone?: Tone
  loading?: boolean
}) {
  return (
    <div className="bg-card border-border min-h-[5.5rem] rounded-xl border px-4 py-3 shadow-sm">
      <p className="text-muted-foreground text-xs font-medium tracking-wide uppercase">{label}</p>
      {loading ? (
        <div className="mt-1.5 grid gap-2" aria-hidden>
          <Skeleton className="h-7 w-20" />
          <Skeleton className="h-3 w-28" />
        </div>
      ) : (
        <>
          <p
            className={cn(
              'font-heading mt-1 text-2xl font-semibold tabular-nums tracking-wide',
              tone === 'ok' && 'text-[color:var(--pf-signal)]',
              tone === 'warn' && 'text-[color:var(--pf-warn)]',
              tone === 'bad' && 'text-destructive',
            )}
          >
            {value}
          </p>
          {hint ? <p className="text-muted-foreground mt-1 text-xs">{hint}</p> : null}
        </>
      )}
    </div>
  )
}
