import type { OrderStatus, PackageStatus } from '@/lib/domain-status'

/** Mirrors API FulfillmentRules - gate UI actions by domain status. */

export function canPackOrder(status: string | null | undefined): boolean {
  return status === 'Received' || status === 'Packing'
}

export function canSortPackage(status: string | null | undefined): boolean {
  return status === 'Packed' || status === 'Created'
}

export function canShipPackage(
  status: string | null | undefined,
  hasActiveShipment: boolean,
): boolean {
  if (hasActiveShipment) return false
  return status === 'ReadyForHandover'
}

export function isOrderStatus(value: string): value is OrderStatus {
  return (
    value === 'Received' ||
    value === 'Packing' ||
    value === 'Packed' ||
    value === 'Shipped' ||
    value === 'Cancelled'
  )
}

export function isPackageStatus(value: string): value is PackageStatus {
  return (
    value === 'Created' ||
    value === 'Packed' ||
    value === 'Sorting' ||
    value === 'ReadyForHandover' ||
    value === 'Shipped' ||
    value === 'Exception'
  )
}

export function packOrderBlockedReason(status: string): string {
  switch (status) {
    case 'Packed':
      return 'Zamówienie jest już spakowane.'
    case 'Shipped':
      return 'Zamówienie zostało już wysłane.'
    case 'Cancelled':
      return 'Zamówienie jest anulowane.'
    default:
      return `Status „${status}” nie pozwala na pakowanie.`
  }
}

export function sortPackageBlockedReason(status: string): string {
  switch (status) {
    case 'ReadyForHandover':
      return 'Paczka wyszła już z sortowni (gotowa do wysyłki).'
    case 'Sorting':
      return 'Paczka jest już w sortowaniu.'
    case 'Shipped':
      return 'Paczka została już wysłana.'
    case 'Exception':
      return 'Paczka ma otwarty incydent.'
    default:
      return `Status „${status}” nie pozwala na sortowanie.`
  }
}

export function shipPackageBlockedReason(status: string): string {
  switch (status) {
    case 'Packed':
    case 'Created':
      return 'Najpierw przepuść paczkę przez sortownię.'
    case 'Shipped':
      return 'Paczka została już wysłana.'
    case 'Exception':
      return 'Paczka ma otwarty incydent.'
    default:
      return `Status „${status}” nie pozwala na wysyłkę.`
  }
}
