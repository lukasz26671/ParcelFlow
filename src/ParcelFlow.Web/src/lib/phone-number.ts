import { parsePhoneNumberFromString, type CountryCode } from 'libphonenumber-js'

export function normalizePhoneNumber(value: string | null | undefined, country?: string | null) {
  const phone = value?.trim()
  if (!phone) return null

  const candidateRegion = country?.trim().toUpperCase()
  const region = candidateRegion && /^[A-Z]{2}$/.test(candidateRegion)
    ? (candidateRegion as CountryCode)
    : 'PL'
  const parsed = parsePhoneNumberFromString(phone, region)

  return parsed?.isValid() ? parsed.number : null
}

export function isValidPhoneNumber(value: string | null | undefined, country?: string | null) {
  return !value?.trim() || normalizePhoneNumber(value, country) !== null
}