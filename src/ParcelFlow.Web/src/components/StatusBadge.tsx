import { Badge } from '@/components/ui/badge'
import { statusLabel, statusTone } from '@/lib/status'
import { cn } from '@/lib/utils'

export function StatusBadge({ status, className }: { status: string; className?: string }) {
  const tone = statusTone(status)
  return (
    <Badge
      variant="secondary"
      className={cn(
        'normal-case tracking-normal',
        tone === 'ok' &&
          'border-transparent bg-[color-mix(in_oklch,var(--pf-signal)_16%,transparent)] text-foreground',
        tone === 'warn' &&
          'border-transparent bg-[color-mix(in_oklch,var(--pf-warn)_20%,transparent)] text-foreground',
        tone === 'bad' && 'border-transparent bg-destructive/10 text-destructive',
        className,
      )}
    >
      {statusLabel(status)}
    </Badge>
  )
}
