export type ShipmentListItem = {
  id: string
  trackingNumber: string
  packageId: string
  packageNumber: string
  carrierId: string
  carrierName: string
  status: string
  shippedAtUtc: string | null
  deliveredAtUtc: string | null
  eventCount: number
}

export type ShipmentEvent = {
  id: string
  eventType: string
  occurredAtUtc: string
  notes: string | null
  employeeName: string | null
}

export type ShipmentDetail = {
  id: string
  trackingNumber: string
  packageId: string
  packageNumber: string
  carrierId: string
  carrierName: string
  sortingZoneId: string | null
  sortingZoneName: string | null
  status: string
  shippedAtUtc: string | null
  deliveredAtUtc: string | null
  events: ShipmentEvent[]
}

export type CarrierLookup = { id: string; code: string; name: string }
export type SortingZoneLookup = { id: string; code: string; name: string }
export type PackageLookup = {
  id: string
  packageNumber: string
  orderNumber: string
  status: string
  hasActiveShipment: boolean
}

export type CreateShipmentPayload = {
  trackingNumber?: string | null
  packageId: string
  carrierId: string
  sortingZoneId?: string | null
  employeeId?: string | null
  eventNotes?: string | null
}
