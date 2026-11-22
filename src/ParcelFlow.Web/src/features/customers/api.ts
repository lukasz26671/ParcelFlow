import { apiFetch } from '@/lib/api/client'
import { toQueryString, type ListQuery, type PagedResult } from '@/lib/api/paging'
import type { CreateCustomerPayload, CustomerDetail, CustomerListItem } from './types'

export function fetchCustomers(query: ListQuery = {}) {
  return apiFetch<PagedResult<CustomerListItem>>(
    `/api/customers${toQueryString({ page: 1, pageSize: 100, sortBy: 'name', sortDir: 'asc', ...query })}`,
  )
}

export function createCustomer(payload: CreateCustomerPayload) {
  return apiFetch<CustomerDetail>('/api/customers', {
    method: 'POST',
    body: JSON.stringify(payload),
    suppressGlobalError: true,
  })
}
