import { describe, expect, it } from 'vitest'
import type { StartShipmentSimulationPayload } from './simulation-types'

function buildStartPayload(input: {
  enabled: boolean
  mode: 'Live' | 'Historical'
  rangeFrom: string
  rangeTo: string
  seed: string
  speed: string
  maxPerTick: string
}): StartShipmentSimulationPayload | null {
  if (!input.enabled) return null
  const speedMultiplier = Number(input.speed) || 1
  const maxShipmentsPerTick = Number(input.maxPerTick) || 25
  const seed = input.seed.trim() ? Number(input.seed) : null
  return {
    mode: input.mode,
    rangeFromUtc: input.mode === 'Historical' && input.rangeFrom ? `${input.rangeFrom}T00:00:00.000Z` : null,
    rangeToUtc: input.mode === 'Historical' && input.rangeTo ? `${input.rangeTo}T00:00:00.000Z` : null,
    seed: seed != null && Number.isFinite(seed) ? seed : null,
    speedMultiplier,
    maxShipmentsPerTick,
  }
}

describe('shipment simulation start payload', () => {
  it('builds live payload without range', () => {
    const payload = buildStartPayload({
      enabled: true,
      mode: 'Live',
      rangeFrom: '2026-01-01',
      rangeTo: '2026-01-10',
      seed: '99',
      speed: '4',
      maxPerTick: '10',
    })

    expect(payload).toEqual({
      mode: 'Live',
      rangeFromUtc: null,
      rangeToUtc: null,
      seed: 99,
      speedMultiplier: 4,
      maxShipmentsPerTick: 10,
    })
  })

  it('builds historical payload with dates', () => {
    const payload = buildStartPayload({
      enabled: true,
      mode: 'Historical',
      rangeFrom: '2026-02-01',
      rangeTo: '2026-02-05',
      seed: '',
      speed: '8',
      maxPerTick: '25',
    })

    expect(payload?.mode).toBe('Historical')
    expect(payload?.rangeFromUtc).toBe('2026-02-01T00:00:00.000Z')
    expect(payload?.rangeToUtc).toBe('2026-02-05T00:00:00.000Z')
    expect(payload?.seed).toBeNull()
  })

  it('returns null when simulation switch is off', () => {
    expect(
      buildStartPayload({
        enabled: false,
        mode: 'Live',
        rangeFrom: '',
        rangeTo: '',
        seed: '',
        speed: '1',
        maxPerTick: '25',
      }),
    ).toBeNull()
  })
})
