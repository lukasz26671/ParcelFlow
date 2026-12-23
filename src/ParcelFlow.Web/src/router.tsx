import {
  createRootRouteWithContext,
  createRoute,
  createRouter,
  Outlet,
  redirect,
} from '@tanstack/react-router'
import { AppShell } from '@/components/layout/AppShell'
import { RouteErrorFallback } from '@/components/AppErrorFallback'
import type { Session } from '@/features/session/types'
import { canAccessPath } from '@/features/session/workspace-config'
import { lazyPage } from '@/lib/lazy-page'

export type RouterContext = {
  session: Session | null
  sessionLoading: boolean
}

const AccessDeniedPage = lazyPage(() => import('@/routes/access-denied-page'), 'AccessDeniedPage')
const CustomersPage = lazyPage(() => import('@/routes/customers-page'), 'CustomersPage', 'record-customers')
const DashboardPage = lazyPage(() => import('@/routes/dashboard-page'), 'DashboardPage', 'dashboard')
const ConveyorsPage = lazyPage(() => import('@/routes/conveyors-page'), 'ConveyorsPage')
const ExceptionsPage = lazyPage(() => import('@/routes/exceptions-page'), 'ExceptionsPage', 'record-exceptions')
const NotFoundPage = lazyPage(() => import('@/routes/not-found-page'), 'NotFoundPage')
const OrdersPage = lazyPage(() => import('@/routes/orders-page'), 'OrdersPage', 'record-orders')
const PackagesPage = lazyPage(() => import('@/routes/packages-page'), 'PackagesPage', 'record-packages')
const PackingPage = lazyPage(() => import('@/routes/packing-page'), 'PackingPage')
const PackingWorkstationPage = lazyPage(
  () => import('@/routes/packing-workstation-page'),
  'PackingWorkstationPage',
  'packing',
)
const ProductsPage = lazyPage(() => import('@/routes/products-page'), 'ProductsPage', 'record-products')
const ReportsPage = lazyPage(() => import('@/routes/reports-page'), 'ReportsPage', 'reports')
const SettingsPage = lazyPage(() => import('@/routes/settings-page'), 'SettingsPage')
const ShipmentsPage = lazyPage(() => import('@/routes/shipments-page'), 'ShipmentsPage', 'record-shipments')
const ShippingWorkstationPage = lazyPage(
  () => import('@/routes/shipping-workstation-page'),
  'ShippingWorkstationPage',
  'shipping',
)
const ShipmentSimulatorPage = lazyPage(
  () => import('@/routes/shipment-simulator-page'),
  'ShipmentSimulatorPage',
)
const SortingWorkstationPage = lazyPage(
  () => import('@/routes/sorting-workstation-page'),
  'SortingWorkstationPage',
  'sorting',
)
const SupervisorPage = lazyPage(() => import('@/routes/supervisor-page'), 'SupervisorPage')
const SystemPage = lazyPage(() => import('@/routes/system-page'), 'SystemPage')
const WorkPage = lazyPage(() => import('@/routes/work-page'), 'WorkPage')

function requirePermission(pathname: string, context: RouterContext) {
  if (context.sessionLoading) return
  const permissions = context.session?.permissions ?? []
  if (!context.session?.isAuthenticated || !canAccessPath(pathname, permissions)) {
    throw redirect({ to: '/access-denied' })
  }
}

const rootRoute = createRootRouteWithContext<RouterContext>()({
  component: () => <Outlet />,
})

const appLayoutRoute = createRoute({
  getParentRoute: () => rootRoute,
  id: 'app',
  component: AppShell,
})

const indexRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/',
  beforeLoad: ({ context }) => requirePermission('/', context),
  component: DashboardPage,
})

const workRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/work',
  component: WorkPage,
})

const workSupervisorRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/work/supervisor',
  beforeLoad: ({ context }) => requirePermission('/work/supervisor', context),
  component: SupervisorPage,
})

const accessDeniedRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/access-denied',
  component: AccessDeniedPage,
})

const customersRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/customers',
  beforeLoad: ({ context }) => requirePermission('/customers', context),
  component: CustomersPage,
})

const productsRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/products',
  beforeLoad: ({ context }) => requirePermission('/products', context),
  component: ProductsPage,
})

const ordersRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/orders',
  beforeLoad: ({ context }) => requirePermission('/orders', context),
  component: OrdersPage,
})

const packagesRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/packages',
  beforeLoad: ({ context }) => requirePermission('/packages', context),
  component: PackagesPage,
})

const packingRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/packing',
  beforeLoad: ({ context }) => requirePermission('/packing', context),
  component: PackingPage,
})

const workPackingRoute = createRoute({
  getParentRoute: () => rootRoute,
  path: '/work/packing',
  beforeLoad: ({ context }) => requirePermission('/work/packing', context),
  component: PackingWorkstationPage,
})

const workSortingRoute = createRoute({
  getParentRoute: () => rootRoute,
  path: '/work/sorting',
  beforeLoad: ({ context }) => requirePermission('/work/sorting', context),
  component: SortingWorkstationPage,
})

const workShippingRoute = createRoute({
  getParentRoute: () => rootRoute,
  path: '/work/shipping',
  beforeLoad: ({ context }) => requirePermission('/work/shipping', context),
  component: ShippingWorkstationPage,
})

const workShippingSimulatorRoute = createRoute({
  getParentRoute: () => rootRoute,
  path: '/work/shipping-simulator',
  beforeLoad: ({ context }) => requirePermission('/work/shipping-simulator', context),
  component: ShipmentSimulatorPage,
})

const shipmentsRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/shipments',
  beforeLoad: ({ context }) => requirePermission('/shipments', context),
  component: ShipmentsPage,
})

const exceptionsRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/exceptions',
  beforeLoad: ({ context }) => requirePermission('/exceptions', context),
  component: ExceptionsPage,
})

const conveyorsRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/conveyors',
  beforeLoad: ({ context }) => requirePermission('/conveyors', context),
  component: ConveyorsPage,
})

const reportsRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/reports',
  beforeLoad: ({ context }) => requirePermission('/reports', context),
  component: ReportsPage,
})

const systemRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/system',
  beforeLoad: ({ context }) => requirePermission('/system', context),
  component: SystemPage,
})

const diagnosticsRedirect = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/diagnostics',
  beforeLoad: () => {
    throw redirect({ to: '/system' })
  },
})

const settingsRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/settings',
  component: SettingsPage,
})

const catchAllRoute = createRoute({
  getParentRoute: () => appLayoutRoute,
  path: '/$',
  component: NotFoundPage,
})

const routeTree = rootRoute.addChildren([
  appLayoutRoute.addChildren([
    indexRoute,
    workRoute,
    workSupervisorRoute,
    accessDeniedRoute,
    customersRoute,
    productsRoute,
    ordersRoute,
    packagesRoute,
    packingRoute,
    shipmentsRoute,
    exceptionsRoute,
    conveyorsRoute,
    reportsRoute,
    systemRoute,
    diagnosticsRedirect,
    settingsRoute,
    catchAllRoute,
  ]),
  workPackingRoute,
  workSortingRoute,
  workShippingRoute,
  workShippingSimulatorRoute,
])

export const router = createRouter({
  routeTree,
  defaultPreload: 'intent',
  defaultErrorComponent: RouteErrorFallback,
  context: {
    session: null,
    sessionLoading: true,
  },
})

declare module '@tanstack/react-router' {
  interface Register {
    router: typeof router
  }
}
