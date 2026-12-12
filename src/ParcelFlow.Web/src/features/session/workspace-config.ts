import { Permissions, type Permission } from './types'

export type WorkspaceId = 'office' | 'packing' | 'sorting' | 'shipping' | 'supervisor'

export type WorkspaceDef = {
  id: WorkspaceId
  label: string
  description: string
  path: string
  /** Any of these permissions unlocks the workspace in the picker. */
  anyOf: Permission[]
  /** When set, all listed permissions are required (AND). Takes precedence over anyOf. */
  allOf?: Permission[]
}

export type NavPermissionItem = {
  to: string
  label: string
  permission?: Permission | null
}

export const workspaces: WorkspaceDef[] = [
  {
    id: 'office',
    label: 'Biuro',
    description: 'Rejestry, klienci, produkty i pełna nawigacja desktopowa.',
    path: '/',
    anyOf: [Permissions.OrdersRead, Permissions.OrdersCreate, Permissions.UsersManage],
  },
  {
    id: 'packing',
    label: 'Pakowanie',
    description: 'Stanowisko pakowania - kolejka zamówień i etykiety.',
    path: '/work/packing',
    anyOf: [Permissions.PackagesPack],
  },
  {
    id: 'sorting',
    label: 'Sortownia',
    description: 'Przypisywanie paczek do stref (symulacja linii).',
    path: '/work/sorting',
    anyOf: [Permissions.SortationRead, Permissions.SortationAssign],
  },
  {
    id: 'shipping',
    label: 'Wysyłki',
    description: 'Tworzenie wysyłek i nr przesyłki wewnętrznych.',
    path: '/work/shipping',
    anyOf: [Permissions.ShipmentsRead, Permissions.ShipmentsCreate],
  },
  {
    id: 'supervisor',
    label: 'Nadzór',
    description: 'Kolejki, incydenty wymagające decyzji i raporty.',
    path: '/work/supervisor',
    anyOf: [Permissions.ReportsRead],
    allOf: [Permissions.ReportsRead, Permissions.IncidentsResolve],
  },
]

export const routePermissions: Record<string, Permission | null> = {
  '/': Permissions.OrdersRead,
  '/orders': Permissions.OrdersRead,
  '/customers': Permissions.OrdersRead,
  '/products': Permissions.OrdersRead,
  '/packages': Permissions.PackagesRead,
  '/packing': Permissions.PackagesPack,
  '/work/packing': Permissions.PackagesPack,
  '/work/sorting': Permissions.SortationRead,
  '/work/shipping': Permissions.ShipmentsRead,
  '/work/shipping-simulator': Permissions.ShipmentsSimulate,
  '/shipments': Permissions.ShipmentsRead,
  '/exceptions': Permissions.IncidentsRead,
  '/conveyors': Permissions.SortationRead,
  '/reports': Permissions.ReportsRead,
  '/system': Permissions.SystemRead,
  '/settings': null,
  '/work': null,
  '/access-denied': null,
}

/** Routes that require every listed permission (AND). */
export const routePermissionAllOf: Record<string, readonly Permission[]> = {
  '/work/supervisor': [Permissions.ReportsRead, Permissions.IncidentsResolve],
}

export function canAccessPath(pathname: string, permissions: readonly string[]): boolean {
  const allOf = routePermissionAllOf[pathname]
  if (allOf) {
    return allOf.every((p) => permissions.includes(p))
  }
  const exact = routePermissions[pathname]
  if (exact === null) return true
  if (exact) return permissions.includes(exact)
  const match = Object.entries(routePermissions).find(
    ([path]) => path !== '/' && pathname.startsWith(path),
  )
  if (!match) {
    const allOfPrefix = Object.entries(routePermissionAllOf).find(
      ([path]) => path !== '/' && pathname.startsWith(path),
    )
    if (allOfPrefix) {
      return allOfPrefix[1].every((p) => permissions.includes(p))
    }
    return true
  }
  const [, permission] = match
  return permission == null || permissions.includes(permission)
}

export function canAccessWorkspace(
  workspace: WorkspaceDef,
  permissions: readonly string[],
): boolean {
  const byDef = workspace.allOf?.length
    ? workspace.allOf.every((p) => permissions.includes(p))
    : workspace.anyOf.some((p) => permissions.includes(p))
  if (!byDef) return false
  return canAccessPath(workspace.path, permissions)
}

/**
 * Home route after persona switch / impersonation.
 * Admin → pulpit; ops roles → their workstation; otherwise first accessible workspace.
 */
export function defaultLandingPath(permissions: readonly string[]): string {
  if (permissions.includes(Permissions.UsersManage)) return '/'

  const byId = (id: WorkspaceId) => workspaces.find((w) => w.id === id)!

  // Supervisor before pack/sort/ship (those roles also carry station perms).
  if (canAccessWorkspace(byId('supervisor'), permissions)) return byId('supervisor').path

  if (
    permissions.includes(Permissions.PackagesPack) &&
    canAccessWorkspace(byId('packing'), permissions)
  ) {
    return byId('packing').path
  }
  if (
    permissions.includes(Permissions.SortationAssign) &&
    canAccessWorkspace(byId('sorting'), permissions)
  ) {
    return byId('sorting').path
  }
  if (
    permissions.includes(Permissions.ShipmentsCreate) &&
    canAccessWorkspace(byId('shipping'), permissions)
  ) {
    return byId('shipping').path
  }

  if (canAccessWorkspace(byId('office'), permissions)) return '/'

  const first = workspaces.find((w) => canAccessWorkspace(w, permissions))
  return first?.path ?? '/work'
}

const PENDING_HOME_KEY = 'parcelflow.pending-home'

export function markPendingHomeRedirect(): void {
  if (typeof sessionStorage === 'undefined') return
  sessionStorage.setItem(PENDING_HOME_KEY, '1')
}

export function consumePendingHomeRedirect(): boolean {
  if (typeof sessionStorage === 'undefined') return false
  if (sessionStorage.getItem(PENDING_HOME_KEY) !== '1') return false
  sessionStorage.removeItem(PENDING_HOME_KEY)
  return true
}
