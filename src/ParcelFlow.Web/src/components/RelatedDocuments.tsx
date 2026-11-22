import { EntityLink } from '@/components/EntityLink'
import { StatusBadge } from '@/components/StatusBadge'
import { cn } from '@/lib/utils'

export type RelatedPackageLink = {
  id: string
  packageNumber: string
  status: string
  shipmentId: string | null
  trackingNumber: string | null
  openExceptionId: string | null
  openExceptionNumber: string | null
}

type RelatedDocumentsProps = {
  packages: RelatedPackageLink[]
  className?: string
}

/** Linked packages / shipments / open incidents for an order detail. */
export function RelatedDocuments({ packages, className }: RelatedDocumentsProps) {
  return (
    <div className={cn('grid gap-2', className)}>
      <div>
        <h3 className="font-heading text-base font-semibold tracking-wide">Powiązane dokumenty</h3>
        <p className="text-muted-foreground text-xs">
          Paczki, nr przesyłki i otwarte incydenty z tego zamówienia.
        </p>
      </div>
      {packages.length === 0 ? (
        <p className="text-muted-foreground text-sm">Brak paczek — spakuj zamówienie na stanowisku.</p>
      ) : (
        <ul className="grid gap-2">
          {packages.map((pkg) => (
            <li
              key={pkg.id}
              className="border-border flex flex-wrap items-center justify-between gap-2 rounded-lg border px-3 py-2"
            >
              <div className="min-w-0 space-y-1">
                <div className="flex flex-wrap items-center gap-2">
                  <EntityLink kind="packages" id={pkg.id}>
                    <span className="font-medium tabular-nums">{pkg.packageNumber}</span>
                  </EntityLink>
                  <StatusBadge status={pkg.status} />
                </div>
                <div className="text-muted-foreground flex flex-wrap gap-x-3 gap-y-1 text-xs">
                  {pkg.shipmentId && pkg.trackingNumber ? (
                    <span>
                      Nr przesyłki:{' '}
                      <EntityLink kind="shipments" id={pkg.shipmentId}>
                        {pkg.trackingNumber}
                      </EntityLink>
                    </span>
                  ) : (
                    <span>Brak wysyłki</span>
                  )}
                  {pkg.openExceptionId && pkg.openExceptionNumber ? (
                    <span>
                      Incydent:{' '}
                      <EntityLink kind="exceptions" id={pkg.openExceptionId}>
                        {pkg.openExceptionNumber}
                      </EntityLink>
                    </span>
                  ) : null}
                </div>
              </div>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
