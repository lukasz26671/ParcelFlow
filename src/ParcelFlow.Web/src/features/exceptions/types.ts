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
  exceptionReasonCodeId: string
  reasonCode: string
  reason: string
  notes: string | null
  openedAtUtc: string
  resolvedAtUtc: string | null
}

export type ExceptionCaseDetail = ExceptionCaseListItem

export type ShipmentLookup = {
  id: string
  trackingNumber: string
  packageNumber: string
}

export type ExceptionReasonLookup = {
  id: string
  code: string
  name: string
}

export type CreateExceptionCasePayload = {
  caseNumber?: string | null
  packageId?: string | null
  shipmentId?: string | null
  assignedEmployeeId?: string | null
  exceptionReasonCodeId: string
  notes?: string | null
}
