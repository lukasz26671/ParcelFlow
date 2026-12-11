import type { QueryClient } from '@tanstack/react-query'

/** Query-key prefixes to refresh for a given domain entity change. Never includes session. */
const ENTITY_INVALIDATIONS: Record<string, readonly (readonly string[])[]> = {
  Order: [['orders'], ['dashboard'], ['lookups', 'packages']],
  Package: [['packages'], ['orders'], ['lookups', 'packages'], ['shipments']],
  Shipment: [
    ['shipments'],
    ['packages'],
    ['lookups', 'packages'],
    ['lookups', 'shipments'],
    ['shipment-simulation'],
  ],
  ShipmentSimulationRun: [['shipment-simulation'], ['shipments'], ['exceptions']],
  ExceptionCase: [['exceptions'], ['packages'], ['audit'], ['shipment-simulation']],
  ConveyorLine: [['conveyors'], ['audit']],
  Customer: [['customers'], ['lookups', 'customers'], ['dashboard']],
  Product: [['products'], ['lookups', 'products']],
  ProductCategory: [['lookups', 'product-categories']],
}

const FALLBACK_INVALIDATIONS: readonly (readonly string[])[] = [
  ['orders'],
  ['packages'],
  ['shipments'],
  ['exceptions'],
  ['dashboard'],
  ['audit'],
]

/**
 * Targeted cache refresh for SignalR `operationsChanged`.
 * Avoids blanket invalidateQueries() which storms GETs (and trips API rate limits).
 */
export function invalidateForEntity(queryClient: QueryClient, entityType?: string) {
  const prefixes =
    entityType && ENTITY_INVALIDATIONS[entityType]
      ? ENTITY_INVALIDATIONS[entityType]
      : FALLBACK_INVALIDATIONS

  for (const queryKey of prefixes) {
    void queryClient.invalidateQueries({ queryKey: [...queryKey] })
  }
}
