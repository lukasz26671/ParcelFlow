import { describe, expect, it } from 'vitest'
import { parseProblemDetails } from './parseProblemDetails'

describe('parseProblemDetails', () => {
  it('parses a valid problem+json payload', () => {
    const problem = parseProblemDetails(
      {
        type: 'urn:parcelflow:problem:not-found',
        title: 'Resource not found',
        status: 404,
        detail: 'Missing',
        code: 'resource.not_found',
        traceId: 'abc123',
      },
      404,
    )

    expect(problem.code).toBe('resource.not_found')
    expect(problem.traceId).toBe('abc123')
    expect(problem.status).toBe(404)
  })

  it('handles empty payloads safely', () => {
    const problem = parseProblemDetails(null, 500)
    expect(problem.status).toBe(500)
    expect(problem.code).toBe('http.500')
    expect(problem.detail).toContain('Problem Details')
  })

  it('handles invalid shapes without throwing', () => {
    const problem = parseProblemDetails('not-json-object', 502)
    expect(problem.status).toBe(502)
    expect(problem.title).toBe('Nieoczekiwana odpowiedź')
  })

  it('keeps field errors when present', () => {
    const problem = parseProblemDetails(
      {
        status: 422,
        code: 'validation.failed',
        errors: {
          name: ['Name is required.'],
          ignored: 'nope',
        },
      },
      422,
    )

    expect(problem.errors).toEqual({ name: ['Name is required.'] })
  })
})
