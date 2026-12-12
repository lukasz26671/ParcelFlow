export const OrderStatuses = [
  'Received',
  'Packing',
  'Packed',
  'Shipped',
  'Cancelled',
] as const

export type OrderStatus = (typeof OrderStatuses)[number]

export const PackageStatuses = [
  'Created',
  'Packed',
  'Sorting',
  'ReadyForHandover',
  'Shipped',
  'Exception',
] as const

export type PackageStatus = (typeof PackageStatuses)[number]

export const ShipmentStatuses = [
  'Created',
  'HandedOver',
  'InTransit',
  'Delivered',
  'Returned',
] as const

export type ShipmentStatus = (typeof ShipmentStatuses)[number]

export const ExceptionStatuses = ['Open', 'InProgress', 'Resolved'] as const
export type ExceptionStatus = (typeof ExceptionStatuses)[number]

export const ConveyorStatuses = ['Offline', 'Idle', 'Running', 'Faulted'] as const
export type ConveyorStatus = (typeof ConveyorStatuses)[number]
