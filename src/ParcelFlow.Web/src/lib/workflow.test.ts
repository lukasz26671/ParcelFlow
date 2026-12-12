import { describe, expect, it } from 'vitest'
import {
  canPackOrder,
  canShipPackage,
  canSortPackage,
  isOrderStatus,
  isPackageStatus,
  packOrderBlockedReason,
  shipPackageBlockedReason,
  sortPackageBlockedReason,
} from './workflow'

describe('workflow gates', () => {
  it('allows packing for Received and Packing', () => {
    expect(canPackOrder('Received')).toBe(true)
    expect(canPackOrder('Packing')).toBe(true)
    expect(canPackOrder('Packed')).toBe(false)
  })

  it('allows sorting for Packed and Created', () => {
    expect(canSortPackage('Packed')).toBe(true)
    expect(canSortPackage('Created')).toBe(true)
    expect(canSortPackage('ReadyForHandover')).toBe(false)
  })

  it('blocks ship when active shipment exists', () => {
    expect(canShipPackage('ReadyForHandover', true)).toBe(false)
    expect(canShipPackage('ReadyForHandover', false)).toBe(true)
  })

  it('returns Polish blocked reasons', () => {
    expect(packOrderBlockedReason('Cancelled')).toContain('anulowane')
    expect(sortPackageBlockedReason('Exception')).toContain('incydent')
    expect(shipPackageBlockedReason('Packed')).toContain('sortown')
  })

  it('narrows known status unions', () => {
    expect(isOrderStatus('Received')).toBe(true)
    expect(isOrderStatus('Nope')).toBe(false)
    expect(isPackageStatus('ReadyForHandover')).toBe(true)
    expect(isPackageStatus('Nope')).toBe(false)
  })
})
