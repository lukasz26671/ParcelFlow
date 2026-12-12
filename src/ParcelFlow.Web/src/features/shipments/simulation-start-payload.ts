import type {
  ShipmentSimulationMode,
  StartShipmentSimulationPayload,
} from './simulation-types'

export type SimulationStartInput = {
  enabled: boolean
  mode: ShipmentSimulationMode
  rangeFrom: string
  rangeTo: string
  seed: string
  speed: string
  maxPerTick: string
}

export function fromDateInputValue(value: string): string | null {
  if (!value) return null
  return `${value}T00:00:00.000Z`
}

export function toDateInputValue(iso: string | null | undefined): string {
  if (!iso) return ''
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return ''
  return d.toISOString().slice(0, 10)
}

export function buildSimulationStartPayload(
  input: SimulationStartInput,
): StartShipmentSimulationPayload | null {
  if (!input.enabled) return null

  const speedMultiplier = Number(input.speed) || 1
  const maxShipmentsPerTick = Number(input.maxPerTick) || 25
  const seed = input.seed.trim() ? Number(input.seed) : null

  return {
    mode: input.mode,
    rangeFromUtc:
      input.mode === 'Historical' && input.rangeFrom
        ? fromDateInputValue(input.rangeFrom)
        : null,
    rangeToUtc:
      input.mode === 'Historical' && input.rangeTo
        ? fromDateInputValue(input.rangeTo)
        : null,
    seed: seed != null && Number.isFinite(seed) ? seed : null,
    speedMultiplier,
    maxShipmentsPerTick,
  }
}
