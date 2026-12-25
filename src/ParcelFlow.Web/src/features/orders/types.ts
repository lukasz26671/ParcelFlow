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
  discountType: DiscountType | null
  discountValue: number | null
  discountAmount: number
  vatPercent: number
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

export type OrderPriority = 'Normal' | 'Low' | 'High' | 'Urgent'
export type DiscountType = 'FixedAmount' | 'Percentage'

export type SaleType = 'Receipt' | 'Invoice' | 'Net'

export type OrderDetail = {
  saleType: SaleType
  vatAmount: number
  grossAmount: number
  id: string
  orderNumber: string
  customerId: string
  customerName: string
  customerCode: string
  customerEmail: string | null
  customerPhone: string | null
  customerAddressLine1: string | null
  customerCity: string | null
  customerPostalCode: string | null
  customerCountry: string | null
  customerNip: string | null
  customerContactPerson: string | null
  orderedAtUtc: string
  status: string
  priority: OrderPriority
  requestedDeliveryDate: string | null
  discountType: DiscountType | null
  discountValue: number | null
  discountAmount: number
  recipientName: string | null
  recipientPhone: string | null
  deliveryAddressLine1: string | null
  deliveryCity: string | null
  deliveryPostalCode: string | null
  deliveryCountry: string | null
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
  barcode: string | null
  unitPrice: number
  isActive: boolean
  vat: number
}

export type CreateOrderPayload = {
  customerId: string
  orderNumber?: string | null
  notes?: string | null
  priority?: OrderPriority
  saleType?: SaleType
  requestedDeliveryDate?: string | null
  discountType?: DiscountType | null
  discountValue?: number | null
  recipientName?: string | null
  recipientPhone?: string | null
  deliveryAddressLine1?: string | null
  deliveryCity?: string | null
  deliveryPostalCode?: string | null
  deliveryCountry?: string | null
  items: Array<{
    productId: string
    quantity: number
    discountType?: DiscountType | null
    discountValue?: number | null
  }>
}

export type UpdateOrderPayload = Omit<CreateOrderPayload, 'customerId' | 'orderNumber'>
