import { useState } from 'react'
import { Controller, FormProvider, useForm } from 'react-hook-form'
import { useMutation, useQueryClient } from '@tanstack/react-query'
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
import { Switch } from '@/components/ui/switch'
import { createCustomer } from '@/features/customers/api'
import type { CustomerDetail } from '@/features/customers/types'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { isValidPhoneNumber } from '@/lib/phone-number'
import { isValidPolishNip } from '@/lib/polish-nip'

const createCustomerSchema = z.object({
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

type CreateCustomerFormValues = z.infer<typeof createCustomerSchema>

const defaults: CreateCustomerFormValues = {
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
}

type CreateCustomerDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  /** Called after successful create (e.g. select customer on order form). */
  onCreated?: (customer: CustomerDetail) => void
  title?: string
  description?: string
}

export function CreateCustomerDialog({
  open,
  onOpenChange,
  onCreated,
  title = 'Nowy klient',
  description = 'Kod klienta nadamy automatycznie po zapisie.',
}: CreateCustomerDialogProps) {
  const queryClient = useQueryClient()
  const { openDiagnostics } = useErrorPresenter()
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)

  const form = useForm<CreateCustomerFormValues>({
    resolver: zodResolver(createCustomerSchema),
    reValidateMode: 'onChange',
    defaultValues: defaults,
  })

  const createMutation = useMutation({
    mutationFn: createCustomer,
    meta: { suppressGlobalError: true },
    onSuccess: async (created) => {
      setBannerError(null)
      toast.success(`Dodano ${created.name}`, { description: created.code })
      form.reset(defaults)
      await queryClient.invalidateQueries({ queryKey: ['customers'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'customers'] })
      onOpenChange(false)
      onCreated?.(created)
    },
    onError: (error) => {
      if (isValidationProblem(error)) {
        applyProblemFieldErrors(form.setError, error.problem)
        setBannerError(null)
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
        detail: error instanceof Error ? error.message : 'Nieznany błąd.',
      })
    },
  })

  return (
    <Dialog
      open={open}
      onOpenChange={(next) => {
        if (!next) {
          form.reset(defaults)
          setBannerError(null)
        }
        onOpenChange(next)
      }}
    >
      <DialogContent className="flex max-h-[min(92vh,48rem)] w-full flex-col gap-0 overflow-hidden p-0 sm:max-w-2xl">
        <DialogHeader className="border-border gap-1 border-b px-4 py-4 pr-12 sm:px-6">
          <DialogTitle>{title}</DialogTitle>
          <DialogDescription>{description}</DialogDescription>
        </DialogHeader>
        <FormProvider {...form}>
        <form
          className="flex min-h-0 flex-1 flex-col"
          onSubmit={form.handleSubmit((values) => {
            setBannerError(null)
            createMutation.mutate({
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
            })
          })}
        >
          <div className="grid flex-1 content-start gap-3 overflow-y-auto px-4 py-4 sm:px-6">
            {bannerError ? (
              <Alert variant="destructive">
                <AlertTitle>{bannerError.title}</AlertTitle>
                <AlertDescription>{bannerError.detail}</AlertDescription>
              </Alert>
            ) : null}

            <CustomerFormFields idPrefix="quick-customer" />
          </div>
          <DialogFooter className="mx-0 mb-0 sm:items-center sm:justify-between sm:px-6">
            <div className="flex items-center gap-2">
              <Controller
                control={form.control}
                name="isActive"
                render={({ field }) => (
                  <Switch id="quick-customer-active" checked={field.value} onCheckedChange={field.onChange} />
                )}
              />
              <Label htmlFor="quick-customer-active">Klient aktywny</Label>
            </div>
            <div className="flex flex-col-reverse gap-2 sm:flex-row">
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
              Anuluj
            </Button>
            <Button type="submit" disabled={createMutation.isPending}>
              {createMutation.isPending ? 'Zapisywanie…' : 'Zapisz klienta'}
            </Button>
            </div>
          </DialogFooter>
        </form>
        </FormProvider>
      </DialogContent>
    </Dialog>
  )
}
