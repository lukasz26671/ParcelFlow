import { describe, expect, it, vi } from 'vitest'
import { applyProblemFieldErrors } from './applyFieldErrors'

describe('applyProblemFieldErrors', () => {
  it('maps problem.errors onto form fields', () => {
    const setError = vi.fn()
    const applied = applyProblemFieldErrors(setError, {
      status: 422,
      code: 'validation.failed',
      errors: {
        name: ['Nazwa jest wymagana.'],
        weight: ['Waga musi być dodatnia.'],
      },
    })

    expect(applied).toBe(true)
    expect(setError).toHaveBeenCalledWith('name', {
      type: 'server',
      message: 'Nazwa jest wymagana.',
    })
    expect(setError).toHaveBeenCalledWith('weight', {
      type: 'server',
      message: 'Waga musi być dodatnia.',
    })
  })

  it('returns false when there are no field errors', () => {
    const setError = vi.fn()
    const applied = applyProblemFieldErrors(setError, {
      status: 500,
      code: 'system.unexpected_error',
    })

    expect(applied).toBe(false)
    expect(setError).not.toHaveBeenCalled()
  })
})
