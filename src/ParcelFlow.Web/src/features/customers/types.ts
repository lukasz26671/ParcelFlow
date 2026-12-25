export type CustomerListItem = {
  id: string
  code: string
  name: string
  email: string | null
  city: string | null
  country: string | null
  nip: string | null
  contactPerson: string | null
  isActive: boolean
  createdAtUtc: string
  orderCount: number
}

export type CustomerDetail = {
  id: string
  code: string
  name: string
  email: string | null
  phone: string | null
  addressLine1: string | null
  city: string | null
  postalCode: string | null
  country: string | null
  nip: string | null
  contactPerson: string | null
  isActive: boolean
  createdAtUtc: string
  orderCount: number
}

export type CreateCustomerPayload = {
  code?: string | null
  name: string
  email?: string | null
  phone?: string | null
  addressLine1?: string | null
  city?: string | null
  postalCode?: string | null
  country?: string | null
  nip?: string | null
  contactPerson?: string | null
  isActive: boolean
}

export type UpdateCustomerPayload = CreateCustomerPayload
