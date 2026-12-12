import { Controller, type UseFormReturn } from 'react-hook-form'
import { LookupCombobox, type LookupOption } from '@/components/LookupCombobox'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Label } from '@/components/ui/label'
import {
  Sheet,
  SheetContent,
  SheetDescription,
  SheetFooter,
  SheetHeader,
  SheetTitle,
} from '@/components/ui/sheet'
import { Textarea } from '@/components/ui/textarea'

export type CreateShipmentSheetValues = {
  packageId: string
  carrierId: string
  sortingZoneId?: string
  employeeId?: string
  eventNotes?: string
}

type CreateShipmentSheetProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  form: UseFormReturn<CreateShipmentSheetValues>
  packageOptions: LookupOption[]
  carrierOptions: LookupOption[]
  zoneOptions: LookupOption[]
  employeeOptions: LookupOption[]
  bannerError: { title: string; detail: string } | null
  isPending: boolean
  onSubmit: (values: CreateShipmentSheetValues) => void
}

export function CreateShipmentSheet({
  open,
  onOpenChange,
  form,
  packageOptions,
  carrierOptions,
  zoneOptions,
  employeeOptions,
  bannerError,
  isPending,
  onSubmit,
}: CreateShipmentSheetProps) {
  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent side="right" className="w-full gap-0 sm:max-w-lg">
        <SheetHeader>
          <SheetTitle>Nowa wysyłka</SheetTitle>
          <SheetDescription>
            Numer tracking nadamy automatycznie. Wybierz paczkę i przewoźnika.
          </SheetDescription>
        </SheetHeader>
        <form
          className="flex min-h-0 flex-1 flex-col"
          onSubmit={form.handleSubmit(onSubmit)}
        >
          <div className="grid flex-1 gap-4 overflow-y-auto px-4 pb-2">
            {bannerError ? (
              <Alert variant="destructive">
                <AlertTitle>{bannerError.title}</AlertTitle>
                <AlertDescription>{bannerError.detail}</AlertDescription>
              </Alert>
            ) : null}
            <div className="grid gap-2">
              <Label htmlFor="shipment-package">Paczka</Label>
              <Controller
                control={form.control}
                name="packageId"
                render={({ field }) => (
                  <LookupCombobox
                    id="shipment-package"
                    value={field.value}
                    onChange={field.onChange}
                    options={packageOptions}
                    placeholder={
                      packageOptions.length
                        ? 'Wybierz paczkę…'
                        : 'Brak paczek bez aktywnej wysyłki'
                    }
                    emptyText="Najpierw spakuj paczkę."
                    invalid={!!form.formState.errors.packageId}
                  />
                )}
              />
            </div>
            <div className="grid gap-3 sm:grid-cols-2">
              <div className="grid gap-2">
                <Label htmlFor="shipment-carrier">Przewoźnik</Label>
                <Controller
                  control={form.control}
                  name="carrierId"
                  render={({ field }) => (
                    <LookupCombobox
                      id="shipment-carrier"
                      value={field.value}
                      onChange={field.onChange}
                      options={carrierOptions}
                      placeholder="Przewoźnik…"
                      invalid={!!form.formState.errors.carrierId}
                    />
                  )}
                />
              </div>
              <div className="grid gap-2">
                <Label htmlFor="shipment-zone">Strefa sortowania</Label>
                <Controller
                  control={form.control}
                  name="sortingZoneId"
                  render={({ field }) => (
                    <LookupCombobox
                      id="shipment-zone"
                      value={field.value ?? ''}
                      onChange={field.onChange}
                      options={zoneOptions}
                      placeholder="Opcjonalnie…"
                    />
                  )}
                />
              </div>
            </div>
            <div className="grid gap-2">
              <Label htmlFor="shipment-employee">Pracownik</Label>
              <Controller
                control={form.control}
                name="employeeId"
                render={({ field }) => (
                  <LookupCombobox
                    id="shipment-employee"
                    value={field.value ?? ''}
                    onChange={field.onChange}
                    options={employeeOptions}
                    placeholder="Opcjonalnie…"
                  />
                )}
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="eventNotes">Notatka</Label>
              <Textarea id="eventNotes" rows={3} {...form.register('eventNotes')} />
            </div>
          </div>
          <SheetFooter className="border-border border-t">
            <Button type="submit" disabled={isPending || !packageOptions.length}>
              {isPending ? 'Zapisywanie…' : 'Zapisz wysyłkę'}
            </Button>
          </SheetFooter>
        </form>
      </SheetContent>
    </Sheet>
  )
}
