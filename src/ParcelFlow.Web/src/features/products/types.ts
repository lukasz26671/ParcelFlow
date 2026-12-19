export type ProductCategory = {
  id: string
  name: string
}

export type ProductListItem = {
  id: string
  sku: string
  name: string
  categories: ProductCategory[]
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
  productCategoryIds: string[]
  unitPrice: number
  weightKg: number
  isActive: boolean
}

export type UpdateProductPayload = CreateProductPayload

export type CreateProductCategoryPayload = {
  code: string
  name: string
  description?: string | null
}
