import { useEffect, useState } from 'react'
import { Controller, FormProvider, useForm } from 'react-hook-form'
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
import { Label } from '@/components/ui/label'
import { CustomerFormFields } from '@/features/customers/customer-form-fields'
import { FormSkeleton } from '@/components/skeletons'
import { Switch } from '@/components/ui/switch'
import { fetchCustomer, updateCustomer } from '@/features/customers/api'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { getErrorMessage, isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { isValidPhoneNumber } from '@/lib/phone-number'
import { isValidPolishNip } from '@/lib/polish-nip'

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
  nip: z.string().trim().max(18).optional(),
  contactPerson: z.string().trim().max(200).optional(),
  isActive: z.boolean(),
}).superRefine((values, context) => {
  if (!isValidPhoneNumber(values.phone, values.country)) {
    context.addIssue({ code: 'custom', path: ['phone'], message: 'Nieprawidłowy numer telefonu.' })
  }
  if (!isValidPolishNip(values.nip)) {
    context.addIssue({ code: 'custom', path: ['nip'], message: 'NIP musi mieć 10 cyfr i prawidłową sumę kontrolną.' })
  }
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
      nip: '',
      contactPerson: '',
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
      nip: c.nip ?? '',
      contactPerson: c.contactPerson ?? '',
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
        nip: values.nip?.trim() || null,
        contactPerson: values.contactPerson?.trim() || null,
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
      <DialogContent className="flex max-h-[min(92vh,48rem)] w-full flex-col gap-0 overflow-hidden p-0 sm:max-w-2xl">
        <DialogHeader className="border-border gap-1 border-b px-4 py-4 pr-12 sm:px-6">
          <DialogTitle>Edytuj klienta</DialogTitle>
          <DialogDescription>Zaktualizuj dane klienta w kartotece.</DialogDescription>
        </DialogHeader>
        <FormProvider {...form}>
        <form
          className="flex min-h-0 flex-1 flex-col"
          onSubmit={form.handleSubmit((values) => {
            if (!customerId) return
            setBannerError(null)
            saveMutation.mutate(values)
          })}
        >
          <div className="grid flex-1 content-start gap-3 overflow-y-auto px-4 py-4 sm:px-6">
            {detailQuery.isLoading ? <FormSkeleton /> : null}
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
            {detailQuery.isSuccess ? <CustomerFormFields idPrefix="edit-customer" withCode /> : null}
          </div>
          <DialogFooter className="mx-0 mb-0 sm:items-center sm:justify-between sm:px-6">
            <div className="flex items-center gap-2">
              <Controller
                control={form.control}
                name="isActive"
                render={({ field }) => (
                  <Switch id="edit-customer-active" checked={field.value} onCheckedChange={field.onChange} />
                )}
              />
              <Label htmlFor="edit-customer-active">Klient aktywny</Label>
            </div>
            <div className="flex flex-col-reverse gap-2 sm:flex-row">
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
              Anuluj
            </Button>
            <Button
              type="submit"
              disabled={saveMutation.isPending || detailQuery.isLoading || detailQuery.isError}
            >
              {saveMutation.isPending ? 'Zapisywanie…' : 'Zapisz zmiany'}
            </Button>
            </div>
          </DialogFooter>
        </form>
        </FormProvider>
      </DialogContent>
    </Dialog>
  )
}