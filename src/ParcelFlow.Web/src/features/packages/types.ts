export type PackageListItem = {
  id: string
  packageNumber: string
  orderId: string
  orderNumber: string
  packageTypeName: string
  packingStationName: string
  packedByEmployeeName: string
  status: string
  weightKg: number | null
  packedAtUtc: string | null
  itemCount: number
}

export type PackageItem = {
  id: string
  orderItemId: string
  productSku: string
  productName: string
  quantity: number
}

export type PackageDetail = {
  id: string
  packageNumber: string
  orderId: string
  orderNumber: string
  packageTypeId: string
  packageTypeName: string
  packingStationId: string
  packingStationName: string
  packedByEmployeeId: string
  packedByEmployeeName: string
  status: string
  weightKg: number | null
  packedAtUtc: string | null
  items: PackageItem[]
}

export type PackageTypeLookup = { id: string; code: string; name: string }
export type PackingStationLookup = { id: string; code: string; name: string }
export type EmployeeLookup = { id: string; employeeNumber: string; displayName: string }

export type CreatePackagePayload = {
  packageNumber?: string | null
  orderId: string
  packageTypeId: string
  packingStationId: string
  packedByEmployeeId: string
  weightKg?: number | null
  items: Array<{ orderItemId: string; quantity: number }>
}
