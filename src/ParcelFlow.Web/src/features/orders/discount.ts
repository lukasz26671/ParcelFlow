import type { DiscountType } from './types'

export const DISCOUNT_ERROR =
  'Procent: od 1 do 100 (jedno miejsce po przecinku). Kwota: maksymalnie 2 miejsca po przecinku.'

export function calculateDiscount(amount: number, type: 'None' | DiscountType, value?: number) {
  if (type === 'FixedAmount') return Math.min(amount, value ?? 0)
  if (type === 'Percentage') {
    return Math.min(amount, Math.round(amount * (value ?? 0) + Number.EPSILON) / 100)
  }
  return 0
}

export function isValidDiscountValue(type: DiscountType, value: number) {
  const scale = type === 'Percentage' ? 10 : 100
  const hasAllowedPrecision = Math.abs(value * scale - Math.round(value * scale)) < 1e-6
  if (type === 'Percentage') return hasAllowedPrecision && value >= 1 && value <= 100
  return hasAllowedPrecision && value >= 0
}
