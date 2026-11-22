import type { ReactNode } from 'react'
import { Check, Copy } from 'lucide-react'
import { useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { StatusBadge } from '@/components/StatusBadge'
import { cn } from '@/lib/utils'

type DocumentHeaderProps = {
  documentType: string
  number: string
  status?: string
  primaryAction?: ReactNode
  secondaryActions?: ReactNode
  meta?: ReactNode
  className?: string
}

export function DocumentHeader({
  documentType,
  number,
  status,
  primaryAction,
  secondaryActions,
  meta,
  className,
}: DocumentHeaderProps) {
  const [copied, setCopied] = useState(false)

  async function copyNumber() {
    try {
      await navigator.clipboard.writeText(number)
      setCopied(true)
      toast.success(`Skopiowano ${number}`)
      window.setTimeout(() => setCopied(false), 1500)
    } catch {
      toast.error('Nie udało się skopiować numeru')
    }
  }

  return (
    <div className={cn('grid gap-3', className)}>
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div className="min-w-0 space-y-1">
          <p className="text-muted-foreground text-[11px] font-medium tracking-wide uppercase">
            {documentType}
          </p>
          <div className="flex flex-wrap items-center gap-2">
            <h2 className="font-heading text-2xl leading-none font-semibold tracking-wide tabular-nums">
              {number}
            </h2>
            {status ? <StatusBadge status={status} /> : null}
            <Button
              type="button"
              variant="ghost"
              size="icon-xs"
              onClick={() => void copyNumber()}
              aria-label={`Kopiuj numer ${number}`}
            >
              {copied ? <Check className="size-3.5" /> : <Copy className="size-3.5" />}
            </Button>
          </div>
          {meta ? <div className="text-muted-foreground text-xs">{meta}</div> : null}
        </div>
        <div className="flex flex-wrap items-center gap-2">
          {primaryAction}
          {secondaryActions}
        </div>
      </div>
    </div>
  )
}
