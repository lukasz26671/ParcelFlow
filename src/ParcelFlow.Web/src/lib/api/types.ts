export type ApiProblemDetails = {
  type?: string
  title?: string
  status?: number
  detail?: string
  instance?: string
  code?: string
  traceId?: string
  errors?: Record<string, string[]>
}

export type ApiRequestOptions = RequestInit & {
  suppressGlobalError?: boolean
}
