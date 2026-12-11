import { MutationCache, QueryCache, QueryClient } from '@tanstack/react-query'
import { presentError } from '@/features/errors/presentError'
import { isApiProblemError, type ApiProblemError } from '@/lib/api/errors'

function shouldRetryQuery(failureCount: number, error: unknown) {
  if (isApiProblemError(error) && error.status === 429) {
    return false
  }
  return failureCount < 1
}

type ErrorMeta = {
  suppressGlobalError?: boolean
}

let diagnosticsHandler: ((error: ApiProblemError) => void) | undefined

export function setQueryErrorDiagnosticsHandler(
  handler: ((error: ApiProblemError) => void) | undefined,
) {
  diagnosticsHandler = handler
}

function readSuppressFlag(meta: unknown): boolean {
  if (!meta || typeof meta !== 'object') {
    return false
  }

  return Boolean((meta as ErrorMeta).suppressGlobalError)
}

export function createAppQueryClient() {
  return new QueryClient({
    queryCache: new QueryCache({
      onError: (error, query) => {
        presentError(error, {
          suppressGlobalError: readSuppressFlag(query.meta),
          onDiagnostics: diagnosticsHandler,
        })
      },
    }),
    mutationCache: new MutationCache({
      onError: (error, _variables, _context, mutation) => {
        presentError(error, {
          suppressGlobalError: readSuppressFlag(mutation.meta),
          onDiagnostics: diagnosticsHandler,
        })
      },
    }),
    defaultOptions: {
      queries: {
        retry: shouldRetryQuery,
        refetchOnWindowFocus: false,
      },
    },
  })
}
