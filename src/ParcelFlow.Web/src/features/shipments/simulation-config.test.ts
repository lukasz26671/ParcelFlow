import { describe, expect, it } from 'vitest'
import { buildSimulationStartPayload } from './simulation-start-payload'

describe('shipment simulation start payload', () => {
  it('builds live payload without range', () => {
    const payload = buildSimulationStartPayload({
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
    const payload = buildSimulationStartPayload({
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
      buildSimulationStartPayload({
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
