import { describe, expect, it } from 'vitest'
import { queryKeys } from './query-keys'

describe('queryKeys', () => {
  it('keeps SignalR-aligned entity prefixes', () => {
    expect(queryKeys.orders.all).toEqual(['orders'])
    expect(queryKeys.packages.all).toEqual(['packages'])
    expect(queryKeys.shipments.all).toEqual(['shipments'])
    expect(queryKeys.exceptions.all).toEqual(['exceptions'])
    expect(queryKeys.shipmentSimulation.all).toEqual(['shipment-simulation'])
    expect(queryKeys.lookups.packages).toEqual(['lookups', 'packages'])
  })

  it('embeds list query objects in list keys', () => {
    const query = { page: 1, pageSize: 20, sortBy: 'name', sortDir: 'asc' as const }
    expect(queryKeys.customers.list(query)).toEqual(['customers', query])
  })
})
