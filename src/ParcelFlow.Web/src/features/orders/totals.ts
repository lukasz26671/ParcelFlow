const toCents = (value: number) => Math.round((value + Number.EPSILON) * 100) / 100

/** Mirrors OrderTotalsCalculator: order discount spread over VAT rates, rounded once per rate. */
export function calculateOrderTotals(
  lines: ReadonlyArray<{ net: number; vatPercent: number }>,
  orderDiscount: number,
  chargesVat: boolean,
) {
  const subtotal = lines.reduce((sum, line) => sum + line.net, 0)
  const net = toCents(subtotal - orderDiscount)
  if (!chargesVat || subtotal <= 0) return { net, vat: 0, gross: net }

  const byRate = new Map<number, number>()
  for (const line of lines) {
    byRate.set(line.vatPercent, (byRate.get(line.vatPercent) ?? 0) + line.net)
  }
  let vat = 0
  for (const [rate, amount] of byRate) {
    vat += toCents((((amount * net) / subtotal) * rate) / 100)
  }
  vat = toCents(vat)
  return { net, vat, gross: toCents(net + vat) }
}
