import { useEffect, useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { toast } from 'sonner'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { Skeleton } from '@/components/ui/skeleton'
import { Switch } from '@/components/ui/switch'
import { fetchCustomer, updateCustomer } from '@/features/customers/api'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { getErrorMessage, isApiProblemError, isValidationProblem } from '@/lib/api/errors'

const editCustomerSchema = z.object({
  code: z
    .string()
    .trim()
    .min(1, 'Kod jest wymagany.')
    .max(32)
    .regex(/^[A-Za-z0-9-]+$/, 'Dozwolone litery, cyfry i myślniki.'),
  name: z.string().trim().min(1, 'Nazwa jest wymagana.').max(200),
  email: z
    .string()
    .trim()
    .max(256)
    .refine((v) => v.length === 0 || z.email().safeParse(v).success, 'Nieprawidłowy e-mail.')
    .optional(),
  phone: z.string().trim().max(64).optional(),
  addressLine1: z.string().trim().max(256).optional(),
  city: z.string().trim().max(128).optional(),
  postalCode: z.string().trim().max(32).optional(),
  country: z.string().trim().max(64).optional(),
  isActive: z.boolean(),
})

type EditCustomerFormValues = z.infer<typeof editCustomerSchema>

type EditCustomerDialogProps = {
  customerId: string | null
  open: boolean
  onOpenChange: (open: boolean) => void
}

export function EditCustomerDialog({ customerId, open, onOpenChange }: EditCustomerDialogProps) {
  const queryClient = useQueryClient()
  const { openDiagnostics } = useErrorPresenter()
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)

  const detailQuery = useQuery({
    queryKey: ['customers', 'detail', customerId],
    queryFn: () => fetchCustomer(customerId!),
    enabled: open && !!customerId,
  })

  const form = useForm<EditCustomerFormValues>({
    resolver: zodResolver(editCustomerSchema),
    reValidateMode: 'onChange',
    defaultValues: {
      code: '',
      name: '',
      email: '',
      phone: '',
      addressLine1: '',
      city: '',
      postalCode: '',
      country: 'PL',
      isActive: true,
    },
  })

  useEffect(() => {
    if (!detailQuery.data) return
    const c = detailQuery.data
    form.reset({
      code: c.code,
      name: c.name,
      email: c.email ?? '',
      phone: c.phone ?? '',
      addressLine1: c.addressLine1 ?? '',
      city: c.city ?? '',
      postalCode: c.postalCode ?? '',
      country: c.country ?? '',
      isActive: c.isActive,
    })
    setBannerError(null)
  }, [detailQuery.data, form])

  const saveMutation = useMutation({
    mutationFn: (values: EditCustomerFormValues) =>
      updateCustomer(customerId!, {
        code: values.code.trim().toUpperCase(),
        name: values.name.trim(),
        email: values.email?.trim() || null,
        phone: values.phone?.trim() || null,
        addressLine1: values.addressLine1?.trim() || null,
        city: values.city?.trim() || null,
        postalCode: values.postalCode?.trim() || null,
        country: values.country?.trim() || null,
        isActive: values.isActive,
      }),
    meta: { suppressGlobalError: true },
    onSuccess: async (updated) => {
      setBannerError(null)
      toast.success(`Zapisano ${updated.name}`)
      await queryClient.invalidateQueries({ queryKey: ['customers'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'customers'] })
      onOpenChange(false)
    },
    onError: (error) => {
      if (isValidationProblem(error)) {
        applyProblemFieldErrors(form.setError, error.problem)
        setBannerError({
          title: 'Popraw formularz',
          detail: error.problem.detail ?? 'Sprawdź wymagane pola.',
        })
        return
      }
      if (isApiProblemError(error)) {
        setBannerError({
          title: error.problem.title ?? 'Nie udało się zapisać',
          detail: error.problem.detail ?? error.message,
        })
        if (error.status >= 500) openDiagnostics(error.problem)
        return
      }
      setBannerError({
        title: 'Błąd sieci',
        detail: getErrorMessage(error),
      })
    },
  })

  return (
    <Dialog
      open={open}
      onOpenChange={(next) => {
        if (!next) {
          setBannerError(null)
        }
        onOpenChange(next)
      }}
    >
      <DialogContent className="flex max-h-[min(90vh,42rem)] w-full flex-col gap-0 overflow-hidden p-0 sm:max-w-lg">
        <DialogHeader className="border-border gap-1 border-b px-4 py-3 pr-12">
          <DialogTitle>Edytuj klienta</DialogTitle>
          <DialogDescription>Zaktualizuj dane klienta w kartotece.</DialogDescription>
        </DialogHeader>
        <form
          className="flex min-h-0 flex-1 flex-col"
          onSubmit={form.handleSubmit((values) => {
            if (!customerId) return
            setBannerError(null)
            saveMutation.mutate(values)
          })}
        >
          <div className="grid flex-1 gap-3 overflow-y-auto px-4 py-3">
            {detailQuery.isLoading ? (
              <div className="grid gap-2">
                <Skeleton className="h-9 w-full" />
                <Skeleton className="h-9 w-full" />
                <Skeleton className="h-9 w-2/3" />
              </div>
            ) : null}
            {detailQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Nie udało się wczytać klienta</AlertTitle>
                <AlertDescription>{getErrorMessage(detailQuery.error)}</AlertDescription>
              </Alert>
            ) : null}
            {bannerError ? (
              <Alert variant="destructive">
                <AlertTitle>{bannerError.title}</AlertTitle>
                <AlertDescription>{bannerError.detail}</AlertDescription>
              </Alert>
            ) : null}
            {detailQuery.isSuccess ? (
              <>
                <div className="grid gap-2">
                  <Label htmlFor="edit-customer-code">Kod</Label>
                  <Input id="edit-customer-code" {...form.register('code')} />
                  {form.formState.errors.code ? (
                    <p className="text-destructive text-xs">{form.formState.errors.code.message}</p>
                  ) : null}
                </div>
                <div className="grid gap-2">
                  <Label htmlFor="edit-customer-name">Nazwa</Label>
                  <Input id="edit-customer-name" {...form.register('name')} />
                  {form.formState.errors.name ? (
                    <p className="text-destructive text-xs">{form.formState.errors.name.message}</p>
                  ) : null}
                </div>
                <div className="grid gap-3 sm:grid-cols-2">
                  <div className="grid gap-2">
                    <Label htmlFor="edit-customer-email">E-mail</Label>
                    <Input id="edit-customer-email" type="email" {...form.register('email')} />
                  </div>
                  <div className="grid gap-2">
                    <Label htmlFor="edit-customer-phone">Telefon</Label>
                    <Input id="edit-customer-phone" {...form.register('phone')} />
                  </div>
                </div>
                <div className="grid gap-2">
                  <Label htmlFor="edit-customer-address">Adres</Label>
                  <Input id="edit-customer-address" {...form.register('addressLine1')} />
                </div>
                <div className="grid gap-3 sm:grid-cols-3">
                  <div className="grid gap-2">
                    <Label htmlFor="edit-customer-city">Miasto</Label>
                    <Input id="edit-customer-city" {...form.register('city')} />
                  </div>
                  <div className="grid gap-2">
                    <Label htmlFor="edit-customer-postal">Kod pocztowy</Label>
                    <Input id="edit-customer-postal" {...form.register('postalCode')} />
                  </div>
                  <div className="grid gap-2">
                    <Label htmlFor="edit-customer-country">Kraj</Label>
                    <Input id="edit-customer-country" {...form.register('country')} />
                  </div>
                </div>
                <div className="flex items-center justify-between rounded-sm border px-3 py-2.5">
                  <Label htmlFor="edit-customer-active">Klient aktywny</Label>
                  <Controller
                    control={form.control}
                    name="isActive"
                    render={({ field }) => (
                      <Switch
                        id="edit-customer-active"
                        checked={field.value}
                        onCheckedChange={field.onChange}
                      />
                    )}
                  />
                </div>
              </>
            ) : null}
          </div>
          <DialogFooter className="mx-0 mb-0">
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
              Anuluj
            </Button>
            <Button
              type="submit"
              disabled={saveMutation.isPending || detailQuery.isLoading || detailQuery.isError}
            >
              {saveMutation.isPending ? 'Zapisywanie…' : 'Zapisz zmiany'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}