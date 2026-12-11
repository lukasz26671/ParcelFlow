export type ShipmentSimulationMode = 'Live' | 'Historical'

export type ShipmentSimulationRunStatus =
  | 'Idle'
  | 'Running'
  | 'Paused'
  | 'Completed'
  | 'Failed'
  | 'Stopped'

export type ShipmentSimulationDecisionLog = {
  id: string
  turnNumber: number
  turnId: string
  shipmentId: string
  trackingNumber: string
  statusBefore: string
  statusAfter: string
  action: string
  scenario: string | null
  virtualTimeUtc: string
  exceptionCaseId: string | null
  createdAtUtc: string
}

export type ShipmentSimulationStatus = {
  id: string
  mode: ShipmentSimulationMode | string
  status: ShipmentSimulationRunStatus | string
  isEnabled: boolean
  rangeFromUtc: string | null
  rangeToUtc: string | null
  currentVirtualDateUtc: string | null
  turnNumber: number
  seed: number
  speedMultiplier: number
  maxShipmentsPerTick: number
  stepsCompleted: number
  deliveredCount: number
  returnedCount: number
  exceptionCount: number
  eligibleShipmentCount: number
  lastError: string | null
  lastCompletedTurnId: string | null
  recentDecisions: ShipmentSimulationDecisionLog[]
}

export type StartShipmentSimulationPayload = {
  mode: ShipmentSimulationMode
  rangeFromUtc?: string | null
  rangeToUtc?: string | null
  seed?: number | null
  speedMultiplier?: number
  maxShipmentsPerTick?: number
}
