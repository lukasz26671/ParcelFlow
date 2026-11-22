import { beforeEach, describe, expect, it, vi } from 'vitest'
import { ApiNetworkError, ApiProblemError } from '@/lib/api/errors'
import { presentError, shouldSuppressGlobalError } from './presentError'

vi.mock('sonner', () => ({
  toast: {
    error: vi.fn(),
    success: vi.fn(),
    message: vi.fn(),
  },
}))

describe('presentError', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('suppresses validation problems for global presentation', () => {
    const error = new ApiProblemError(
      {
        status: 422,
        code: 'validation.failed',
        errors: { name: ['Wymagane'] },
      },
      422,
    )

    expect(shouldSuppressGlobalError(error)).toBe(true)
    expect(presentError(error)).toBeNull()
  })

  it('suppresses when metadata asks for it', () => {
    const error = new ApiNetworkError()
    expect(presentError(error, { suppressGlobalError: true })).toBeNull()
  })

  it('suppresses 403 forbidden without toast spam', () => {
    const error = new ApiProblemError(
      {
        status: 403,
        title: 'Forbidden',
        detail: 'You do not have permission to perform this operation.',
        code: 'auth.forbidden',
      },
      403,
    )

    expect(shouldSuppressGlobalError(error)).toBe(true)
    expect(presentError(error)).toBeNull()
  })

  it('returns conflict presentation without treating it as silent', () => {
    const error = new ApiProblemError(
      {
        status: 409,
        title: 'Konflikt',
        detail: 'Stan się zmienił.',
        code: 'resource.conflict',
        traceId: 'trace-1',
      },
      409,
    )

    const result = presentError(error)
    expect(result?.kind).toBe('conflict')
    expect(result?.problem?.traceId).toBe('trace-1')
  })
})
