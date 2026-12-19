export function formatMoney(value: number) {
  return new Intl.NumberFormat('pl-PL', { style: 'currency', currency: 'PLN' }).format(value)
}

export function formatDateTime(value: string | null | undefined) {
  const date = value ? new Date(value) : null
  if (!date || Number.isNaN(date.getTime())) return '-'
  return new Intl.DateTimeFormat('pl-PL', {
    dateStyle: 'medium',
    timeStyle: 'short',
  }).format(date)
}

export function formatDate(value: string | null | undefined) {
  const date = value ? new Date(value) : null
  if (!date || Number.isNaN(date.getTime())) return '-'
  return new Intl.DateTimeFormat('pl-PL', { dateStyle: 'medium' }).format(date)
}

export function formatNumber(value: number, fractionDigits = 0) {
  return value.toLocaleString('pl-PL', {
    maximumFractionDigits: fractionDigits,
    minimumFractionDigits: 0,
  })
}
