import { apiFetch } from '@/lib/api/client'
import { toQueryString, type ListQuery, type PagedResult } from '@/lib/api/paging'
import type { CreateOrderPayload, OrderDetail, OrderListItem, UpdateOrderPayload } from './types'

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

export function updateOrder(orderId: string, payload: UpdateOrderPayload) {
  return apiFetch<OrderDetail>(`/api/orders/${orderId}`, {
    method: 'PUT',
    body: JSON.stringify(payload),
  })
}

export function ordersExportUrl(query: ListQuery = {}) {
  return `/api/orders/export.csv${toQueryString(query)}`
}

export function addOrderItem(
  orderId: string,
  payload: {
    productId: string
    quantity: number
    discountType?: 'FixedAmount' | 'Percentage' | null
    discountValue?: number | null
  },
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

export function refreshOrderItemPrice(orderId: string, itemId: string) {
  return apiFetch<OrderDetail>(`/api/orders/${orderId}/items/${itemId}/refresh-price`, {
    method: 'POST',
  })
}

export function removeOrderItem(orderId: string, itemId: string) {
  return apiFetch<OrderDetail>(`/api/orders/${orderId}/items/${itemId}`, {
    method: 'DELETE',
  })
}
