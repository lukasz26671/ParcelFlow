export type OrderListItem = {
  id: string
  orderNumber: string
  customerId: string
  customerName: string
  orderedAtUtc: string
  status: string
  totalAmount: number
  itemCount: number
}

export type OrderItem = {
  id: string
  productId: string
  productSku: string
  productName: string
  quantity: number
  unitPrice: number
  lineTotal: number
}

export type OrderRelatedPackage = {
  id: string
  packageNumber: string
  status: string
  shipmentId: string | null
  trackingNumber: string | null
  openExceptionId: string | null
  openExceptionNumber: string | null
}

export type OrderDetail = {
  id: string
  orderNumber: string
  customerId: string
  customerName: string
  orderedAtUtc: string
  status: string
  notes: string | null
  totalAmount: number
  items: OrderItem[]
  packages: OrderRelatedPackage[]
}

export type CustomerLookup = {
  id: string
  code: string
  name: string
  email: string | null
}

export type ProductLookup = {
  id: string
  sku: string
  name: string
  unitPrice: number
  isActive: boolean
}

export type CreateOrderPayload = {
  customerId: string
  orderNumber?: string | null
  notes?: string | null
  items: Array<{ productId: string; quantity: number }>
}
