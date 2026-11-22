import { apiFetch } from '@/lib/api/client'
import { toQueryString, type ListQuery, type PagedResult } from '@/lib/api/paging'
import type {
  CreateProductCategoryPayload,
  CreateProductPayload,
  ProductCategoryLookup,
  ProductDetail,
  ProductListItem,
} from './types'

export function fetchProducts(query: ListQuery = {}) {
  return apiFetch<PagedResult<ProductListItem>>(
    `/api/products${toQueryString({ page: 1, pageSize: 100, sortBy: 'sku', sortDir: 'asc', ...query })}`,
  )
}

export function createProduct(payload: CreateProductPayload) {
  return apiFetch<ProductDetail>('/api/products', {
    method: 'POST',
    body: JSON.stringify(payload),
    suppressGlobalError: true,
  })
}

export function createProductCategory(payload: CreateProductCategoryPayload) {
  return apiFetch<ProductCategoryLookup>('/api/product-categories', {
    method: 'POST',
    body: JSON.stringify(payload),
    suppressGlobalError: true,
  })
}

export function fetchProductCategoryLookups() {
  return apiFetch<ProductCategoryLookup[]>('/api/lookups/product-categories')
}
