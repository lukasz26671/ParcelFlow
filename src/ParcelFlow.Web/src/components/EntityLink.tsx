import { Link } from '@tanstack/react-router'
import { cn } from '@/lib/utils'

type EntityKind = 'orders' | 'packages' | 'shipments' | 'exceptions' | 'customers' | 'products'

const paths = {
  orders: '/orders',
  packages: '/packages',
  shipments: '/shipments',
  exceptions: '/exceptions',
  customers: '/customers',
  products: '/products',
} as const

type EntityLinkProps = {
  kind: EntityKind
  id: string
  children: React.ReactNode
  className?: string
}

/** Navigates to a related record and focuses it via `#id`. */
export function EntityLink({ kind, id, children, className }: EntityLinkProps) {
  return (
    <Link
      to={paths[kind]}
      hash={id}
      className={cn(
        'text-primary hover:text-primary/80 font-medium underline-offset-4 hover:underline',
        className,
      )}
    >
      {children}
    </Link>
  )
}
