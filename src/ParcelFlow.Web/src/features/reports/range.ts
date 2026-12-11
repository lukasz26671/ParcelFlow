export function isoDayUtc(date: Date) {
  return date.toISOString().slice(0, 10)
}

export function defaultReportRange(days = 60) {
  const to = new Date()
  const from = new Date()
  from.setUTCDate(from.getUTCDate() - (days - 1))
  return { from: isoDayUtc(from), to: isoDayUtc(to) }
}

export function rangeEndingToday(days: number) {
  return defaultReportRange(days)
}

export function formatPlDate(isoDay: string) {
  const [y, m, d] = isoDay.split('-').map(Number)
  if (!y || !m || !d) return isoDay
  return new Date(Date.UTC(y, m - 1, d)).toLocaleDateString('pl-PL', {
    day: '2-digit',
    month: 'short',
  })
}

export function formatPlRange(from: string, to: string) {
  return `${new Date(from).toLocaleDateString('pl-PL')} – ${new Date(to).toLocaleDateString('pl-PL')}`
}
