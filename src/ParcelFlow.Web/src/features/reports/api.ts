import { apiFetch } from '@/lib/api/client'

export type DailyThroughput = {
  day: string
  ordersReceived: number
  packagesPacked: number
}

export type FulfillmentReport = {
  fromDate: string
  toDate: string
  ordersReceived: number
  ordersCompleted: number
  averageOrderToPackageHours: number | null
  throughputByDay: DailyThroughput[]
}

export type PackingStationStat = {
  stationId: string
  stationName: string
  operatorName: string | null
  packageCount: number
  averagePackMinutes: number | null
}

export type PackingStationReport = {
  fromDate: string
  toDate: string
  stations: PackingStationStat[]
}

export type ConveyorLineStat = {
  lineId: string
  code: string
  name: string
  status: string
  zoneCount: number
  shipmentCount: number
}

export type SortingZoneStat = {
  zoneId: string
  code: string
  name: string
  lineCode: string
  shipmentCount: number
}

export type ConveyorReport = {
  fromDate: string
  toDate: string
  lines: ConveyorLineStat[]
  zones: SortingZoneStat[]
  unassignedShipments: number
  exceptionLinkedPackages: number
}

export type ExceptionReasonStat = { reason: string; count: number }

export type ExceptionSlaReport = {
  fromDate: string
  toDate: string
  openCount: number
  inProgressCount: number
  resolvedCount: number
  averageResolutionHours: number | null
  overdueOpenCount: number
  byReason: ExceptionReasonStat[]
}

function rangeQuery(from: string, to: string) {
  return `?from=${encodeURIComponent(from)}&to=${encodeURIComponent(to)}`
}

export function fetchFulfillmentReport(from: string, to: string) {
  return apiFetch<FulfillmentReport>(`/api/reports/fulfillment${rangeQuery(from, to)}`)
}

export function fetchPackingStationReport(from: string, to: string) {
  return apiFetch<PackingStationReport>(`/api/reports/packing-stations${rangeQuery(from, to)}`)
}

export function fetchConveyorReport(from: string, to: string) {
  return apiFetch<ConveyorReport>(`/api/reports/conveyor-sorting${rangeQuery(from, to)}`)
}

export function fetchExceptionSlaReport(from: string, to: string) {
  return apiFetch<ExceptionSlaReport>(`/api/reports/exceptions-sla${rangeQuery(from, to)}`)
}

export function fulfillmentCsvUrl(from: string, to: string) {
  return `/api/reports/fulfillment/export.csv${rangeQuery(from, to)}`
}
