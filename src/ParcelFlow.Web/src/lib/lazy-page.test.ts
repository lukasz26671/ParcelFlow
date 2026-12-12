import { describe, expect, it } from 'vitest'
import { queryKeys } from './query-keys'

describe('maui bundle split readiness', () => {
  it('isolates reports keys so reports chunk can load independently', () => {
    expect(queryKeys.reports.all[0]).toBe('reports')
    expect(queryKeys.reports.fulfillment('2026-01-01', '2026-01-31')[1]).toBe('fulfillment')
  })
})
