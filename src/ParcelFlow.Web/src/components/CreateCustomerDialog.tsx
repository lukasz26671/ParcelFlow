import { useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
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
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { Switch } from '@/components/ui/switch'
import { createCustomer } from '@/features/customers/api'
import type { CustomerDetail } from '@/features/customers/types'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { isApiProblemError, isValidationProblem } from '@/lib/api/errors'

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
  isActive: z.boolean(),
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
      <DialogContent className="flex max-h-[min(90vh,40rem)] w-full flex-col gap-0 overflow-hidden p-0 sm:max-w-lg">
        <DialogHeader className="border-border gap-1 border-b px-4 py-3 pr-12">
          <DialogTitle>{title}</DialogTitle>
          <DialogDescription>{description}</DialogDescription>
        </DialogHeader>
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
              isActive: values.isActive,
            })
          })}
        >
          <div className="grid flex-1 gap-3 overflow-y-auto px-4 py-3">
            {bannerError ? (
              <Alert variant="destructive">
                <AlertTitle>{bannerError.title}</AlertTitle>
                <AlertDescription>{bannerError.detail}</AlertDescription>
              </Alert>
            ) : null}

            <div className="grid gap-2">
              <Label htmlFor="quick-customer-name">Nazwa</Label>
              <Input id="quick-customer-name" autoFocus {...form.register('name')} />
              {form.formState.errors.name ? (
                <p className="text-destructive text-xs">{form.formState.errors.name.message}</p>
              ) : null}
            </div>

            <div className="grid gap-3 sm:grid-cols-2">
              <div className="grid gap-2">
                <Label htmlFor="quick-customer-email">E-mail</Label>
                <Input id="quick-customer-email" type="email" {...form.register('email')} />
              </div>
              <div className="grid gap-2">
                <Label htmlFor="quick-customer-phone">Telefon</Label>
                <Input id="quick-customer-phone" {...form.register('phone')} />
              </div>
            </div>

            <div className="grid gap-2">
              <Label htmlFor="quick-customer-address">Adres</Label>
              <Input id="quick-customer-address" {...form.register('addressLine1')} />
            </div>

            <div className="grid gap-3 sm:grid-cols-3">
              <div className="grid gap-2">
                <Label htmlFor="quick-customer-city">Miasto</Label>
                <Input id="quick-customer-city" {...form.register('city')} />
              </div>
              <div className="grid gap-2">
                <Label htmlFor="quick-customer-postal">Kod pocztowy</Label>
                <Input id="quick-customer-postal" {...form.register('postalCode')} />
              </div>
              <div className="grid gap-2">
                <Label htmlFor="quick-customer-country">Kraj</Label>
                <Input id="quick-customer-country" {...form.register('country')} />
              </div>
            </div>

            <div className="flex items-center justify-between rounded-sm border px-3 py-2.5">
              <Label htmlFor="quick-customer-active">Klient aktywny</Label>
              <Controller
                control={form.control}
                name="isActive"
                render={({ field }) => (
                  <Switch
                    id="quick-customer-active"
                    checked={field.value}
                    onCheckedChange={field.onChange}
                  />
                )}
              />
            </div>
          </div>
          <DialogFooter className="mx-0 mb-0">
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
              Anuluj
            </Button>
            <Button type="submit" disabled={createMutation.isPending}>
              {createMutation.isPending ? 'Zapisywanie…' : 'Zapisz klienta'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
