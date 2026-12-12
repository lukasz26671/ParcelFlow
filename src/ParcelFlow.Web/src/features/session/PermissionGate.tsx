import type { ReactNode } from 'react'
import { useSession } from './SessionProvider'
import type { Permission } from './types'

type PermissionGateProps = {
  permission: Permission
  children: ReactNode
  fallback?: ReactNode
}

/** UX-only gate - API remains the security boundary. */
export function PermissionGate({ permission, children, fallback = null }: PermissionGateProps) {
  const { hasPermission, isLoading } = useSession()
  if (isLoading) return null
  if (!hasPermission(permission)) return <>{fallback}</>
  return <>{children}</>
}
