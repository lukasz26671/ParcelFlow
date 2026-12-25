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
  vat: number
  weightKg: number
  isActive: boolean
  description: string | null
  barcode: string | null
  lengthCm: number | null
  widthCm: number | null
  heightCm: number | null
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
  vat: number
  weightKg: number
  isActive: boolean
  description?: string | null
  barcode?: string | null
  lengthCm?: number
  widthCm?: number
  heightCm?: number
}

export type UpdateProductPayload = CreateProductPayload

export type CreateProductCategoryPayload = {
  code: string
  name: string
  description?: string | null
}
