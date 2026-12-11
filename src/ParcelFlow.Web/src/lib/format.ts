export function formatMoney(value: number) {
  return new Intl.NumberFormat('pl-PL', { style: 'currency', currency: 'PLN' }).format(value)
}

export function formatDateTime(value: string) {
  return new Intl.DateTimeFormat('pl-PL', {
    dateStyle: 'medium',
    timeStyle: 'short',
  }).format(new Date(value))
}

export function formatDate(value: string) {
  return new Intl.DateTimeFormat('pl-PL', { dateStyle: 'medium' }).format(new Date(value))
}

export function formatNumber(value: number, fractionDigits = 0) {
  return value.toLocaleString('pl-PL', {
    maximumFractionDigits: fractionDigits,
    minimumFractionDigits: 0,
  })
}
