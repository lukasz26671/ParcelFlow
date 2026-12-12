import type { QueryClient } from '@tanstack/react-query'
import { queryKeys } from '@/lib/query-keys'

const ENTITY_INVALIDATIONS: Record<string, readonly (readonly string[])[]> = {
  Order: [queryKeys.orders.all, queryKeys.dashboard, queryKeys.lookups.packages],
  Package: [
    queryKeys.packages.all,
    queryKeys.orders.all,
    queryKeys.lookups.packages,
    queryKeys.shipments.all,
  ],
  Shipment: [
    queryKeys.shipments.all,
    queryKeys.packages.all,
    queryKeys.lookups.packages,
    queryKeys.lookups.shipments,
    queryKeys.shipmentSimulation.all,
  ],
  ShipmentSimulationRun: [
    queryKeys.shipmentSimulation.all,
    queryKeys.shipments.all,
    queryKeys.exceptions.all,
  ],
  ExceptionCase: [
    queryKeys.exceptions.all,
    queryKeys.packages.all,
    queryKeys.audit.all,
    queryKeys.shipmentSimulation.all,
  ],
  ConveyorLine: [queryKeys.conveyors.all, queryKeys.audit.all],
  Customer: [queryKeys.customers.all, queryKeys.lookups.customers, queryKeys.dashboard],
  Product: [queryKeys.products.all, queryKeys.lookups.products],
  ProductCategory: [queryKeys.lookups.productCategories],
}

const FALLBACK_INVALIDATIONS: readonly (readonly string[])[] = [
  queryKeys.orders.all,
  queryKeys.packages.all,
  queryKeys.shipments.all,
  queryKeys.exceptions.all,
  queryKeys.dashboard,
  queryKeys.audit.all,
]

export function invalidateForEntity(queryClient: QueryClient, entityType?: string) {
  const prefixes =
    entityType && ENTITY_INVALIDATIONS[entityType]
      ? ENTITY_INVALIDATIONS[entityType]
      : FALLBACK_INVALIDATIONS

  for (const queryKey of prefixes) {
    void queryClient.invalidateQueries({ queryKey: [...queryKey] })
  }
}
