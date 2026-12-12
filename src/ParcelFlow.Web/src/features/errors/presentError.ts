import { toast } from 'sonner'
import {
  isApiNetworkError,
  isApiProblemError,
  isValidationProblem,
  type ApiProblemError,
} from '@/lib/api/errors'
import type { ApiProblemDetails } from '@/lib/api/types'

export type ErrorPresentation = {
  problem?: ApiProblemDetails
  status?: number
  title: string
  description: string
  kind: 'toast' | 'conflict' | 'silent'
}

type PresentOptions = {
  suppressGlobalError?: boolean
  onDiagnostics?: (error: ApiProblemError) => void
}

export function shouldSuppressGlobalError(error: unknown, suppressGlobalError?: boolean): boolean {
  if (suppressGlobalError) {
    return true
  }

  if (isValidationProblem(error)) {
    return true
  }

  // Expected RBAC denials - pages should gate UI; avoid toast spam on 401/403.
  if (isApiProblemError(error) && (error.status === 401 || error.status === 403)) {
    return true
  }

  return false
}

export function presentError(error: unknown, options: PresentOptions = {}): ErrorPresentation | null {
  if (shouldSuppressGlobalError(error, options.suppressGlobalError)) {
    return null
  }

  if (isApiNetworkError(error)) {
    toast.error('Brak połączenia z API', {
      description: error.message,
    })
    return {
      kind: 'toast',
      title: 'Brak połączenia z API',
      description: error.message,
    }
  }

  if (isApiProblemError(error)) {
    const title = error.problem.title ?? 'Operacja nie powiodła się'
    const description = error.problem.detail ?? error.message
    const traceHint = error.problem.traceId
      ? ` Identyfikator śledzenia: ${error.problem.traceId}`
      : ''

    if (error.status === 409) {
      return {
        kind: 'conflict',
        problem: error.problem,
        status: error.status,
        title,
        description,
      }
    }

    toast.error(title, {
      description: `${description}${traceHint}`,
      action: {
        label: 'Szczegóły',
        onClick: () => options.onDiagnostics?.(error),
      },
    })

    return {
      kind: 'toast',
      problem: error.problem,
      status: error.status,
      title,
      description,
    }
  }

  toast.error('Nieoczekiwany błąd interfejsu', {
    description: error instanceof Error ? error.message : 'Wystąpił nieznany błąd.',
  })

  return {
    kind: 'toast',
    title: 'Nieoczekiwany błąd interfejsu',
    description: error instanceof Error ? error.message : 'Wystąpił nieznany błąd.',
  }
}
