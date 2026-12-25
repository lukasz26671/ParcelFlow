const weights = [6, 5, 7, 2, 3, 4, 5, 6, 7]

export function normalizePolishNip(value: string | null | undefined) {
  const compact = value?.trim().replace(/[\s-]/g, '')
  if (!compact || !/^\d{10}$/.test(compact)) return null

  const checksum = weights.reduce((sum, weight, index) => sum + Number(compact[index]) * weight, 0)
  return checksum % 11 === Number(compact[9]) ? compact : null
}

export function isValidPolishNip(value: string | null | undefined) {
  return !value?.trim() || normalizePolishNip(value) !== null
}