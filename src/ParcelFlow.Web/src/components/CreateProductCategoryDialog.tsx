import { useState } from 'react'
import { useForm } from 'react-hook-form'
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
import { createProductCategory } from '@/features/products/api'
import type { ProductCategoryLookup } from '@/features/products/types'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { isApiProblemError, isValidationProblem } from '@/lib/api/errors'

const schema = z.object({
  code: z
    .string()
    .trim()
    .min(1, 'Kod jest wymagany.')
    .max(32)
    .regex(/^[A-Za-z0-9-]+$/, 'Dozwolone litery, cyfry i myślniki.'),
  name: z.string().trim().min(1, 'Nazwa jest wymagana.').max(128),
  description: z.string().trim().max(512).optional(),
})

type FormValues = z.infer<typeof schema>

const defaults: FormValues = {
  code: '',
  name: '',
  description: '',
}

type CreateProductCategoryDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  onCreated?: (category: ProductCategoryLookup) => void
}

export function CreateProductCategoryDialog({
  open,
  onOpenChange,
  onCreated,
}: CreateProductCategoryDialogProps) {
  const queryClient = useQueryClient()
  const { openDiagnostics } = useErrorPresenter()
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)

  const form = useForm<FormValues>({
    resolver: zodResolver(schema),
    reValidateMode: 'onChange',
    defaultValues: defaults,
  })

  const createMutation = useMutation({
    mutationFn: createProductCategory,
    meta: { suppressGlobalError: true },
    onSuccess: async (created) => {
      setBannerError(null)
      toast.success(`Dodano kategorię ${created.name}`, { description: created.code })
      form.reset(defaults)
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'product-categories'] })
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
      <DialogContent className="flex max-h-[min(90vh,28rem)] w-full flex-col gap-0 overflow-hidden p-0 sm:max-w-md">
        <DialogHeader className="border-border gap-1 border-b px-4 py-3 pr-12">
          <DialogTitle>Nowa kategoria</DialogTitle>
          <DialogDescription>Kod i nazwa - potem wybierzesz ją przy produkcie.</DialogDescription>
        </DialogHeader>
        <form
          className="flex min-h-0 flex-1 flex-col"
          onSubmit={form.handleSubmit((values) => {
            setBannerError(null)
            createMutation.mutate({
              code: values.code.trim(),
              name: values.name.trim(),
              description: values.description?.trim() || null,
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
              <Label htmlFor="category-code">Kod</Label>
              <Input id="category-code" placeholder="np. ELEC" autoFocus {...form.register('code')} />
              {form.formState.errors.code ? (
                <p className="text-destructive text-xs">{form.formState.errors.code.message}</p>
              ) : null}
            </div>
            <div className="grid gap-2">
              <Label htmlFor="category-name">Nazwa</Label>
              <Input id="category-name" placeholder="np. Elektronika" {...form.register('name')} />
              {form.formState.errors.name ? (
                <p className="text-destructive text-xs">{form.formState.errors.name.message}</p>
              ) : null}
            </div>
            <div className="grid gap-2">
              <Label htmlFor="category-description">Opis (opcjonalnie)</Label>
              <Input id="category-description" {...form.register('description')} />
            </div>
          </div>
          <DialogFooter className="mx-0 mb-0">
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
              Anuluj
            </Button>
            <Button type="submit" disabled={createMutation.isPending}>
              {createMutation.isPending ? 'Zapisywanie…' : 'Zapisz kategorię'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
