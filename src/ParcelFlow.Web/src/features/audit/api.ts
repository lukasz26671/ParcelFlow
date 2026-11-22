import { apiFetch } from '@/lib/api/client'
import type { PagedResult } from '@/lib/api/paging'

export type AuditEntry = {
  id: string
  occurredAtUtc: string
  entityType: string
  entityId: string | null
  action: string
  summary: string
}

export type AuditQuery = {
  page?: number
  pageSize?: number
  entityType?: string
  entityId?: string
}

export function fetchAuditEntries(query: AuditQuery = {}) {
  const qs = new URLSearchParams()
  qs.set('page', String(query.page ?? 1))
  qs.set('pageSize', String(query.pageSize ?? 30))
  if (query.entityType) qs.set('entityType', query.entityType)
  if (query.entityId) qs.set('entityId', query.entityId)
  return apiFetch<PagedResult<AuditEntry>>(`/api/audit?${qs}`)
}
