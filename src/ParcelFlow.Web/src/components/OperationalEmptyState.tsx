import type { ReactNode } from 'react'
import {
  Empty,
  EmptyContent,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from '@/components/ui/empty'
import { cn } from '@/lib/utils'

type OperationalEmptyStateProps = {
  icon: ReactNode
  title: string
  description: string
  action?: ReactNode
  /** `embedded` - no frame, use inside cards that have a border because margins can be off */
  variant?: 'standalone' | 'embedded'
}

export function OperationalEmptyState({
  icon,
  title,
  description,
  action,
  variant = 'standalone',
}: OperationalEmptyStateProps) {
  return (
    <Empty
      className={cn(
        variant === 'standalone'
          ? 'border-border/70 rounded-xl border border-dashed py-10'
          : 'p-0 py-6',
      )}
    >
      <EmptyHeader>
        <EmptyMedia variant="icon">{icon}</EmptyMedia>
        <EmptyTitle>{title}</EmptyTitle>
        <EmptyDescription>{description}</EmptyDescription>
      </EmptyHeader>
      {action ? <EmptyContent>{action}</EmptyContent> : null}
    </Empty>
  )
}
