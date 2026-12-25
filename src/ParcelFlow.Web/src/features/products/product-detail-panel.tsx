import { DetailRow } from '@/components/DetailRow'
import { DetailSection } from '@/components/DetailSection'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import type { ProductListItem } from '@/features/products/types'
import { formatMoney } from '@/lib/format'

export function ProductDetailPanel({
  product,
  onEdit,
}: {
  product: ProductListItem
  onEdit: () => void
}) {
  const dimension = (value: number | null) => (value == null ? null : `${value} cm`)

  return (
    <div className="grid gap-4 text-sm">
      <div className="flex items-start justify-between gap-3">
        <div className="grid min-w-0 gap-1">
          <h2 className="font-heading text-xl leading-tight font-semibold break-words">
            {product.name}
          </h2>
          <div className="flex items-center gap-2">
            <span className="text-muted-foreground tabular-nums">{product.sku}</span>
            <Badge variant={product.isActive ? 'secondary' : 'outline'}>
              {product.isActive ? 'Aktywny' : 'Nieaktywny'}
            </Badge>
          </div>
        </div>
        <Button type="button" size="sm" variant="outline" onClick={onEdit}>
          Edytuj
        </Button>
      </div>
      <dl className="border-border grid gap-1.5 rounded-xl border bg-muted/30 px-3 py-2.5 tabular-nums">
        <div className="flex justify-between gap-3">
          <dt className="text-muted-foreground">Cena netto</dt>
          <dd>{formatMoney(product.unitPrice)}</dd>
        </div>
        <div className="flex justify-between gap-3">
          <dt className="text-muted-foreground">VAT {product.vat}%</dt>
          <dd>{formatMoney((product.unitPrice * product.vat) / 100)}</dd>
        </div>
        <div className="border-border flex justify-between gap-3 border-t pt-1.5 font-semibold">
          <dt>Cena brutto</dt>
          <dd>{formatMoney(product.unitPrice * (1 + product.vat / 100))}</dd>
        </div>
      </dl>
      <DetailSection title="Katalog">
        <DetailRow label="Kategorie">
          {product.categories.map((category) => category.name).join(', ')}
        </DetailRow>
        <DetailRow label="Kod kreskowy">
          {product.barcode ? <span className="tabular-nums">{product.barcode}</span> : null}
        </DetailRow>
        <DetailRow label="Opis">{product.description}</DetailRow>
      </DetailSection>
      <DetailSection title="Logistyka">
        <DetailRow label="Waga">{`${product.weightKg.toFixed(3)} kg`}</DetailRow>
        <DetailRow label="Długość">{dimension(product.lengthCm)}</DetailRow>
        <DetailRow label="Szerokość">{dimension(product.widthCm)}</DetailRow>
        <DetailRow label="Wysokość">{dimension(product.heightCm)}</DetailRow>
      </DetailSection>
    </div>
  )
}
