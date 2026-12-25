import { useQuery } from '@tanstack/react-query'
import { DetailRow } from '@/components/DetailRow'
import { DetailSection } from '@/components/DetailSection'
import { DetailPanelSkeleton } from '@/components/skeletons'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { fetchCustomer } from '@/features/customers/api'
import { getErrorMessage } from '@/lib/api/errors'
import { formatDateTime } from '@/lib/format'

export function CustomerDetailPanel({
  customerId,
  onEdit,
}: {
  customerId: string
  onEdit: () => void
}) {
  const query = useQuery({
    queryKey: ['customers', 'detail', customerId],
    queryFn: () => fetchCustomer(customerId),
  })

  if (query.isLoading) return <DetailPanelSkeleton variant="customer" />
  if (query.isError || !query.data) {
    return (
      <Alert variant="destructive">
        <AlertTitle>Nie udało się wczytać klienta</AlertTitle>
        <AlertDescription>{getErrorMessage(query.error)}</AlertDescription>
      </Alert>
    )
  }

  const customer = query.data
  const locality = [customer.postalCode, customer.city].filter(Boolean).join(' ')

  return (
    <div className="grid gap-4 text-sm">
      <div className="flex items-start justify-between gap-3">
        <div className="grid min-w-0 gap-1">
          <h2 className="font-heading text-xl leading-tight font-semibold break-words">
            {customer.name}
          </h2>
          <div className="flex items-center gap-2">
            <span className="text-muted-foreground tabular-nums">{customer.code}</span>
            <Badge variant={customer.isActive ? 'secondary' : 'outline'}>
              {customer.isActive ? 'Aktywny' : 'Nieaktywny'}
            </Badge>
          </div>
        </div>
        <Button type="button" size="sm" variant="outline" onClick={onEdit}>
          Edytuj
        </Button>
      </div>
      <DetailSection title="Kontakt">
        <DetailRow label="Osoba">{customer.contactPerson}</DetailRow>
        <DetailRow label="E-mail">
          {customer.email ? (
            <a className="underline underline-offset-3" href={`mailto:${customer.email}`}>
              {customer.email}
            </a>
          ) : null}
        </DetailRow>
        <DetailRow label="Telefon">{customer.phone}</DetailRow>
      </DetailSection>
      <DetailSection title="Adres">
        <DetailRow label="Ulica">{customer.addressLine1}</DetailRow>
        <DetailRow label="Miejscowość">{locality}</DetailRow>
        <DetailRow label="Kraj">{customer.country}</DetailRow>
      </DetailSection>
      <DetailSection title="Rozliczenia i historia">
        <DetailRow label="NIP">{customer.nip}</DetailRow>
        <DetailRow label="Zamówienia">
          <span className="tabular-nums">{customer.orderCount}</span>
        </DetailRow>
        <DetailRow label="Dodano">{formatDateTime(customer.createdAtUtc)}</DetailRow>
      </DetailSection>
    </div>
  )
}
