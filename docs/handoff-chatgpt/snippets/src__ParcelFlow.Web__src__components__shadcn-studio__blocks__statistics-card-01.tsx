import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

export type StatisticsCardProps = {
  icon: ReactNode
  value: string
  title: string
  changePercentage: string
  changeLabel?: string
  trend?: 'up' | 'down' | 'neutral'
  className?: string
  footer?: ReactNode
}

/** Dense KPI tile — colour reserved for trend, not decoration. */
export default function StatisticsCard({
  icon,
  value,
  title,
  changePercentage,
  changeLabel,
  trend = 'neutral',
  className,
  footer,
}: StatisticsCardProps) {
  return (
    <div
      className={cn(
        'border-border bg-card flex flex-col gap-3 rounded-xl border p-4 shadow-sm',
        className,
      )}
    >
      <div className="flex items-start justify-between gap-3">
        <div className="text-muted-foreground [&_svg]:size-4">{icon}</div>
        <span
          className={cn(
            'pf-status-dot mt-1',
            trend === 'up' && 'bg-[var(--pf-signal)]',
            trend === 'down' && 'bg-destructive',
            trend === 'neutral' && 'bg-border',
          )}
          aria-hidden
        />
      </div>
      <div>
        <p className="font-heading text-3xl leading-none font-semibold tracking-wide tabular-nums">
          {value}
        </p>
        <p className="mt-2 text-sm font-medium">{title}</p>
        <p className="text-muted-foreground mt-1 text-xs leading-snug">
          <span
            className={cn(
              'font-medium',
              trend === 'up' && 'text-[var(--pf-signal)]',
              trend === 'down' && 'text-destructive',
            )}
          >
            {changePercentage}
          </span>
          {changeLabel ? <> {changeLabel}</> : null}
        </p>
      </div>
      {footer}
    </div>
  )
}
