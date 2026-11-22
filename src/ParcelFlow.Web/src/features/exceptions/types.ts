export type ExceptionCaseListItem = {
  id: string
  caseNumber: string
  packageId: string | null
  packageNumber: string | null
  shipmentId: string | null
  trackingNumber: string | null
  assignedEmployeeId: string | null
  assignedEmployeeName: string | null
  status: string
  reason: string
  openedAtUtc: string
  resolvedAtUtc: string | null
}

export type ExceptionCaseDetail = ExceptionCaseListItem

export type ShipmentLookup = {
  id: string
  trackingNumber: string
  packageNumber: string
}

export type CreateExceptionCasePayload = {
  caseNumber?: string | null
  packageId?: string | null
  shipmentId?: string | null
  assignedEmployeeId?: string | null
  reason: string
}
