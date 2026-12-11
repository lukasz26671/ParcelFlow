import { apiFetch } from '@/lib/api/client'
import { toQueryString, type ListQuery, type PagedResult } from '@/lib/api/paging'
import type {
  CreateExceptionCasePayload,
  ExceptionCaseDetail,
  ExceptionCaseListItem,
  ExceptionReasonLookup,
  ShipmentLookup,
} from './types'

export function fetchExceptionCases(query: ListQuery = {}) {
  return apiFetch<PagedResult<ExceptionCaseListItem>>(
    `/api/exceptions${toQueryString({ page: 1, pageSize: 20, sortBy: 'openedAtUtc', sortDir: 'desc', ...query })}`,
  )
}

export function fetchExceptionCase(id: string) {
  return apiFetch<ExceptionCaseDetail>(`/api/exceptions/${id}`)
}

export function createExceptionCase(payload: CreateExceptionCasePayload) {
  return apiFetch<ExceptionCaseDetail>('/api/exceptions', {
    method: 'POST',
    body: JSON.stringify(payload),
    suppressGlobalError: true,
  })
}

export function resolveExceptionCase(id: string) {
  return apiFetch<ExceptionCaseDetail>(`/api/exceptions/${id}/resolve`, {
    method: 'POST',
    suppressGlobalError: true,
  })
}

export function fetchShipmentLookups() {
  return apiFetch<ShipmentLookup[]>('/api/lookups/shipments')
}

export function fetchExceptionReasonLookups() {
  return apiFetch<ExceptionReasonLookup[]>('/api/lookups/exception-reasons')
}
