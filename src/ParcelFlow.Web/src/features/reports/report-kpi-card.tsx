import { cn } from '@/lib/utils'

type Tone = 'default' | 'ok' | 'warn' | 'bad'

export function ReportKpiCard({
  label,
  value,
  hint,
  tone = 'default',
}: {
  label: string
  value: string
  hint?: string
  tone?: Tone
}) {
  return (
    <div className="bg-card border-border rounded-xl border px-4 py-3 shadow-sm">
      <p className="text-muted-foreground text-xs font-medium tracking-wide uppercase">{label}</p>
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
    </div>
  )
}
