import { apiFetch } from '@/lib/api/client'
import { toQueryString, type ListQuery, type PagedResult } from '@/lib/api/paging'
import type {
  CreateOrderPayload,
  CustomerLookup,
  OrderDetail,
  OrderListItem,
  ProductLookup,
} from './types'

export function fetchOrders(query: ListQuery = {}) {
  return apiFetch<PagedResult<OrderListItem>>(
    `/api/orders${toQueryString({
      page: 1,
      pageSize: 20,
      sortBy: 'orderedAtUtc',
      sortDir: 'desc',
      ...query,
    })}`,
  )
}

export function fetchOrder(orderId: string) {
  return apiFetch<OrderDetail>(`/api/orders/${orderId}`)
}

export function createOrder(payload: CreateOrderPayload) {
  return apiFetch<OrderDetail>('/api/orders', {
    method: 'POST',
    body: JSON.stringify(payload),
    suppressGlobalError: true,
  })
}

export function fetchCustomerLookups() {
  return apiFetch<CustomerLookup[]>('/api/lookups/customers')
}

export function fetchProductLookups() {
  return apiFetch<ProductLookup[]>('/api/lookups/products')
}

export function ordersExportUrl(query: ListQuery = {}) {
  return `/api/orders/export.csv${toQueryString(query)}`
}
