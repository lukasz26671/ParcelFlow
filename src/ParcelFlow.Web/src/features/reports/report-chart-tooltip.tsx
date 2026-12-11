import { formatNumber } from '@/lib/format'

type TooltipItem = {
  name?: string
  value?: number | string
  color?: string
}

export function ReportChartTooltip({
  active,
  payload,
  label,
}: {
  active?: boolean
  payload?: TooltipItem[]
  label?: string
}) {
  if (!active || !payload?.length) return null

  return (
    <div className="bg-popover text-popover-foreground border-border rounded-lg border px-3 py-2 text-xs shadow-md">
      {label ? <p className="mb-1.5 font-medium">{label}</p> : null}
      <ul className="grid gap-1">
        {payload.map((item) => {
          const numeric = typeof item.value === 'number' ? item.value : Number(item.value)
          return (
            <li key={item.name} className="flex items-center justify-between gap-6">
              <span className="flex items-center gap-1.5">
                <span
                  className="size-2 rounded-full"
                  style={{ background: item.color ?? 'var(--color-chart-1)' }}
                />
                {item.name}
              </span>
              <span className="tabular-nums">
                {Number.isFinite(numeric) ? formatNumber(numeric, 2) : String(item.value ?? '—')}
              </span>
            </li>
          )
        })}
      </ul>
    </div>
  )
}
