import type { ApiProblemDetails } from './types'

export class ApiProblemError extends Error {
  readonly problem: ApiProblemDetails
  readonly status: number

  constructor(problem: ApiProblemDetails, status: number) {
    super(problem.detail ?? problem.title ?? 'Operacja nie powiodła się.')
    this.name = 'ApiProblemError'
    this.problem = problem
    this.status = status
  }
}

export class ApiNetworkError extends Error {
  constructor(message = 'Nie można połączyć się z API.') {
    super(message)
    this.name = 'ApiNetworkError'
  }
}

export function isApiProblemError(error: unknown): error is ApiProblemError {
  return error instanceof ApiProblemError
}

export function isApiNetworkError(error: unknown): error is ApiNetworkError {
  return error instanceof ApiNetworkError
}

export const GENERIC_ERROR_MESSAGE = 'Wystąpił nieoczekiwany błąd. Spróbuj ponownie.'

export const API_ERROR_CODES = {
  orderNotEditable: 'order.not_editable',
  orderItemDuplicate: 'order_item.duplicate_product',
} as const

export function isApiErrorCode(error: unknown, code: string): boolean {
  return isApiProblemError(error) && error.problem.code === code
}

export function getErrorMessage(error: unknown, fallback = GENERIC_ERROR_MESSAGE): string {
  if (isApiProblemError(error)) return error.problem.detail ?? error.message
  if (error instanceof Error && error.message) return error.message
  return fallback
}

export function isValidationProblem(error: unknown): error is ApiProblemError {
  return (
    isApiProblemError(error) &&
    (error.status === 422 || error.problem.code === 'validation.failed') &&
    !!error.problem.errors &&
    Object.keys(error.problem.errors).length > 0
  )
}
