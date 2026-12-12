import type { ListQuery } from '@/lib/api/paging'

/** Canonical TanStack Query keys - keep prefixes aligned with SignalR invalidation. */
export const queryKeys = {
  session: (personaKey: string, impersonationKey: string | null, authEpoch: number) =>
    ['session', personaKey, impersonationKey, authEpoch] as const,
  personas: ['personas'] as const,

  orders: {
    all: ['orders'] as const,
    list: (query: ListQuery) => ['orders', query] as const,
    detail: (id: string) => ['orders', id] as const,
    packingQueue: ['orders', 'packing-queue'] as const,
    supervisorPacking: ['orders', 'supervisor-packing'] as const,
  },

  packages: {
    all: ['packages'] as const,
    list: (query: ListQuery) => ['packages', query] as const,
    detail: (id: string) => ['packages', id] as const,
  },

  shipments: {
    all: ['shipments'] as const,
    list: (query: ListQuery) => ['shipments', query] as const,
    detail: (id: string) => ['shipments', id] as const,
    supervisorRecent: ['shipments', 'supervisor-recent'] as const,
  },

  exceptions: {
    all: ['exceptions'] as const,
    list: (query: ListQuery) => ['exceptions', query] as const,
    detail: (id: string) => ['exceptions', id] as const,
    supervisorOpen: ['exceptions', 'supervisor-open'] as const,
  },

  customers: {
    all: ['customers'] as const,
    list: (query: ListQuery) => ['customers', query] as const,
  },

  products: {
    all: ['products'] as const,
    list: (query: ListQuery) => ['products', query] as const,
  },

  conveyors: {
    all: ['conveyors'] as const,
    supervisor: ['conveyors', 'supervisor'] as const,
  },

  dashboard: ['dashboard'] as const,
  audit: {
    all: ['audit'] as const,
    recent: ['audit', 'recent'] as const,
    entity: (entityType: string, entityId: string) => ['audit', entityType, entityId] as const,
  },

  reports: {
    all: ['reports'] as const,
    fulfillment: (from: string, to: string) => ['reports', 'fulfillment', from, to] as const,
    packing: (from: string, to: string) => ['reports', 'packing', from, to] as const,
    conveyor: (from: string, to: string) => ['reports', 'conveyor', from, to] as const,
    exceptionsSla: (from: string, to: string) => ['reports', 'exceptions-sla', from, to] as const,
  },

  shipmentSimulation: {
    all: ['shipment-simulation'] as const,
    status: ['shipment-simulation', 'status'] as const,
  },

  health: ['health'] as const,

  lookups: {
    packages: ['lookups', 'packages'] as const,
    packagesSupervisorShip: ['lookups', 'packages', 'supervisor-ship'] as const,
    shipments: ['lookups', 'shipments'] as const,
    carriers: ['lookups', 'carriers'] as const,
    sortingZones: ['lookups', 'sorting-zones'] as const,
    employees: ['lookups', 'employees'] as const,
    packageTypes: ['lookups', 'package-types'] as const,
    packingStations: ['lookups', 'packing-stations'] as const,
    productCategories: ['lookups', 'product-categories'] as const,
    products: ['lookups', 'products'] as const,
    customers: ['lookups', 'customers'] as const,
    exceptionReasons: ['lookups', 'exception-reasons'] as const,
  },

  commandPalette: (kind: string, term: string) => ['command-palette', kind, term] as const,
} as const
