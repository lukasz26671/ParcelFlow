import type { ReactNode } from 'react'
import {
  Empty,
  EmptyContent,
  EmptyDescription,
  EmptyHeader,
  EmptyMedia,
  EmptyTitle,
} from '@/components/ui/empty'

type OperationalEmptyStateProps = {
  icon: ReactNode
  title: string
  description: string
  action?: ReactNode
}

/** Empty state for registers/workstations — no demo wording. */
export function OperationalEmptyState({
  icon,
  title,
  description,
  action,
}: OperationalEmptyStateProps) {
  return (
    <Empty className="border-border/70 rounded-xl border border-dashed py-10">
      <EmptyHeader>
        <EmptyMedia variant="icon">{icon}</EmptyMedia>
        <EmptyTitle>{title}</EmptyTitle>
        <EmptyDescription>{description}</EmptyDescription>
      </EmptyHeader>
      {action ? <EmptyContent>{action}</EmptyContent> : null}
    </Empty>
  )
}

/** @deprecated Use OperationalEmptyState */