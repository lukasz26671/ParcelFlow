import { QueryClient } from '@tanstack/react-query'
import { describe, expect, it, vi } from 'vitest'
import { invalidateForEntity } from './invalidate-for-entity'

describe('invalidateForEntity', () => {
  it('invalidates only mapped prefixes for a known entity', () => {
    const queryClient = new QueryClient()
    const spy = vi.spyOn(queryClient, 'invalidateQueries')

    invalidateForEntity(queryClient, 'Package')

    expect(spy).toHaveBeenCalledTimes(4)
    expect(spy).toHaveBeenCalledWith({ queryKey: ['packages'] })
    expect(spy).toHaveBeenCalledWith({ queryKey: ['orders'] })
    expect(spy).not.toHaveBeenCalledWith({ queryKey: ['session'] })
    expect(spy).not.toHaveBeenCalledWith({ queryKey: ['reports'] })
  })

  it('invalidates simulation status for ShipmentSimulationRun', () => {
    const queryClient = new QueryClient()
    const spy = vi.spyOn(queryClient, 'invalidateQueries')

    invalidateForEntity(queryClient, 'ShipmentSimulationRun')

    expect(spy).toHaveBeenCalledWith({ queryKey: ['shipment-simulation'] })
    expect(spy).toHaveBeenCalledWith({ queryKey: ['shipments'] })
    expect(spy).not.toHaveBeenCalledWith({ queryKey: ['session'] })
  })

  it('does not blanket-invalidate when entity type is missing', () => {
    const queryClient = new QueryClient()
    const spy = vi.spyOn(queryClient, 'invalidateQueries')

    invalidateForEntity(queryClient, undefined)

    expect(spy.mock.calls.length).toBeGreaterThan(0)
    expect(spy).not.toHaveBeenCalledWith(undefined)
    expect(spy).not.toHaveBeenCalledWith({})
    expect(spy).not.toHaveBeenCalledWith({ queryKey: ['session'] })
  })
})
