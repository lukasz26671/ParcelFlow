import { apiFetch } from '@/lib/api/client'

export type ConveyorLine = {
  id: string
  code: string
  name: string
  status: string
  isActive: boolean
  zoneCount: number
}

export type AssignSortResult = {
  packageId: string
  packageNumber: string
  status: string
  sortingZoneId: string
  sortingZoneCode: string
  shipmentId: string | null
}

export function fetchConveyorLines() {
  return apiFetch<ConveyorLine[]>('/api/conveyors')
}

export function setConveyorStatus(conveyorLineId: string, status: string) {
  return apiFetch<ConveyorLine>(`/api/conveyors/${conveyorLineId}/status`, {
    method: 'POST',
    body: JSON.stringify({ status }),
    suppressGlobalError: true,
  })
}

export function simulateSort(packageId: string, sortingZoneId: string) {
  return apiFetch<AssignSortResult>('/api/conveyors/simulate/sort', {
    method: 'POST',
    body: JSON.stringify({ packageId, sortingZoneId }),
    suppressGlobalError: true,
  })
}
