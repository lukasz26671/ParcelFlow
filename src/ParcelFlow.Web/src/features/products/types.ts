export type ProductListItem = {
  id: string
  sku: string
  name: string
  productCategoryId: string
  categoryName: string
  unitPrice: number
  weightKg: number
  isActive: boolean
}

export type ProductDetail = ProductListItem

export type ProductCategoryLookup = {
  id: string
  code: string
  name: string
}

export type CreateProductPayload = {
  sku: string
  name: string
  productCategoryId: string
  unitPrice: number
  weightKg: number
  isActive: boolean
}

export type CreateProductCategoryPayload = {
  code: string
  name: string
  description?: string | null
}
