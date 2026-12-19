import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

type ErrorPageTemplateProps = {
  icon: ReactNode
  title: string
  description: ReactNode
  /** Short label above the title "404", "403", "Tryb offline" */
  code?: string
  /** `destructive` = error/unexpected fail; `neutral` = expected (404, 403, offline). */
  tone?: 'neutral' | 'destructive'
  /** Buttons / links. Node allows to work outside the router as error boundary too */
  actions?: ReactNode
  /** Extra block under the actions, e.g. technical details. */
  children?: ReactNode
  /** Full viewport height (error boundary, no layout) instead of filling the page content area. */
  fullScreen?: boolean
}

export function ErrorPageTemplate({
  icon,
  title,
  description,
  code,
  tone = 'neutral',
  actions,
  children,
  fullScreen = false,
}: ErrorPageTemplateProps) {
  return (
    <div
      className={cn(
        'mx-auto flex w-full max-w-xl flex-1 flex-col items-center justify-center gap-7 py-20 text-center',
        fullScreen && 'min-h-svh p-6',
      )}
    >
      <div
        className={cn(
          'flex size-16 items-center justify-center rounded-2xl [&_svg]:size-8',
          tone === 'destructive'
            ? 'bg-destructive/10 text-destructive'
            : 'bg-muted text-muted-foreground',
        )}
      >
        {icon}
      </div>
      <div className="space-y-3">
        {code ? (
          <p
            className={cn(
              'font-heading text-base font-semibold tracking-[0.22em] uppercase',
              tone === 'destructive' ? 'text-destructive' : 'text-primary',
            )}
          >
            {code}
          </p>
        ) : null}
        <h1 className="text-3xl font-semibold tracking-tight sm:text-4xl">{title}</h1>
        <div className="text-muted-foreground text-base leading-relaxed">{description}</div>
      </div>
      {actions ? <div className="flex flex-wrap justify-center gap-3 pt-1">{actions}</div> : null}
      {children}
    </div>
  )
}
