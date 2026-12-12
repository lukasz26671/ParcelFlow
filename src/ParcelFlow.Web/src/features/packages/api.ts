import { apiFetch } from '@/lib/api/client'
import { toQueryString, type ListQuery, type PagedResult } from '@/lib/api/paging'
import type { CreatePackagePayload, PackageDetail, PackageListItem } from './types'

export {
  fetchEmployeeLookups,
  fetchPackageTypeLookups,
  fetchPackingStationLookups,
} from '@/features/lookups/api'

export function fetchPackages(query: ListQuery = {}) {
  return apiFetch<PagedResult<PackageListItem>>(
    `/api/packages${toQueryString({ page: 1, pageSize: 20, sortBy: 'packedAtUtc', sortDir: 'desc', ...query })}`,
  )
}

export function fetchPackage(packageId: string) {
  return apiFetch<PackageDetail>(`/api/packages/${packageId}`)
}

export function createPackage(payload: CreatePackagePayload) {
  return apiFetch<PackageDetail>('/api/packages', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export function packageLabelUrl(packageId: string) {
  return `/api/packages/${packageId}/label.pdf`
}
