import { apiFetch } from '@/lib/api/client'
import { toQueryString, type ListQuery, type PagedResult } from '@/lib/api/paging'
import type {
  StartShipmentSimulationPayload,
  ShipmentSimulationStatus,
} from './simulation-types'
import type { CreateShipmentPayload, ShipmentDetail, ShipmentListItem } from './types'

export {
  fetchCarrierLookups,
  fetchPackageLookups,
  fetchSortingZoneLookups,
} from '@/features/lookups/api'

export function fetchShipments(query: ListQuery = {}) {
  return apiFetch<PagedResult<ShipmentListItem>>(
    `/api/shipments${toQueryString({ page: 1, pageSize: 20, sortBy: 'trackingNumber', sortDir: 'asc', ...query })}`,
  )
}

export function fetchShipment(shipmentId: string) {
  return apiFetch<ShipmentDetail>(`/api/shipments/${shipmentId}`)
}

export function createShipment(payload: CreateShipmentPayload) {
  return apiFetch<ShipmentDetail>('/api/shipments', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export function fetchShipmentSimulationStatus() {
  return apiFetch<ShipmentSimulationStatus>('/api/shipment-simulation/status')
}

export function startShipmentSimulation(payload: StartShipmentSimulationPayload) {
  return apiFetch<ShipmentSimulationStatus>('/api/shipment-simulation/start', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export function pauseShipmentSimulation() {
  return apiFetch<ShipmentSimulationStatus>('/api/shipment-simulation/pause', {
    method: 'POST',
  })
}

export function resumeShipmentSimulation() {
  return apiFetch<ShipmentSimulationStatus>('/api/shipment-simulation/resume', {
    method: 'POST',
  })
}

export function stopShipmentSimulation() {
  return apiFetch<ShipmentSimulationStatus>('/api/shipment-simulation/stop', {
    method: 'POST',
  })
}

export function tickShipmentSimulation() {
  return apiFetch<ShipmentSimulationStatus>('/api/shipment-simulation/tick', {
    method: 'POST',
  })
}
