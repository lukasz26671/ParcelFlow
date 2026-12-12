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
