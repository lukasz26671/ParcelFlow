import { apiFetch } from '@/lib/api/client'
import { toQueryString, type ListQuery, type PagedResult } from '@/lib/api/paging'
import type { CreateOrderPayload, OrderDetail, OrderListItem } from './types'

export { fetchCustomerLookups, fetchProductLookups } from '@/features/lookups/api'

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
  })
}

export function ordersExportUrl(query: ListQuery = {}) {
  return `/api/orders/export.csv${toQueryString(query)}`
}

export function addOrderItem(
  orderId: string,
  payload: { productId: string; quantity: number },
) {
  return apiFetch<OrderDetail>(`/api/orders/${orderId}/items`, {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export function updateOrderItem(orderId: string, itemId: string, quantity: number) {
  return apiFetch<OrderDetail>(`/api/orders/${orderId}/items/${itemId}`, {
    method: 'PUT',
    body: JSON.stringify({ quantity }),
  })
}

export function removeOrderItem(orderId: string, itemId: string) {
  return apiFetch<OrderDetail>(`/api/orders/${orderId}/items/${itemId}`, {
    method: 'DELETE',
  })
}
