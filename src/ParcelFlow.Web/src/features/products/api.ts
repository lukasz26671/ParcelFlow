import { apiFetch } from '@/lib/api/client'
import { toQueryString, type ListQuery, type PagedResult } from '@/lib/api/paging'
import type {
  CreateProductCategoryPayload,
  CreateProductPayload,
  ProductCategoryLookup,
  ProductDetail,
  ProductListItem,
  UpdateProductPayload,
} from './types'

export { fetchProductCategoryLookups } from '@/features/lookups/api'

export function fetchProducts(query: ListQuery = {}) {
  return apiFetch<PagedResult<ProductListItem>>(
    `/api/products${toQueryString({ page: 1, pageSize: 100, sortBy: 'sku', sortDir: 'asc', ...query })}`,
  )
}

export function createProduct(payload: CreateProductPayload) {
  return apiFetch<ProductDetail>('/api/products', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export function updateProduct(productId: string, payload: UpdateProductPayload) {
  return apiFetch<ProductDetail>(`/api/products/${productId}`, {
    method: 'PUT',
    body: JSON.stringify(payload),
  })
}

export function createProductCategory(payload: CreateProductCategoryPayload) {
  return apiFetch<ProductCategoryLookup>('/api/product-categories', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}
