import { useEffect, useMemo, useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { createColumnHelper, type SortingState } from '@tanstack/react-table'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { Boxes, MoreHorizontal, Plus, Tags } from 'lucide-react'
import { toast } from 'sonner'
import { CreateProductCategoryDialog } from '@/components/CreateProductCategoryDialog'
import { EntityDataTable, PaginationBar } from '@/components/data-table/EntityDataTable'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { ListToolbar } from '@/components/ListToolbar'
import { MultiSelectCombobox } from '@/components/MultiSelectCombobox'
import { PageHeader } from '@/components/PageHeader'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { DetailPanelSkeleton, TableListSkeleton } from '@/components/skeletons'
import { Switch } from '@/components/ui/switch'
import {
  createProduct,
  fetchProductCategoryLookups,
  fetchProducts,
  updateProduct,
} from '@/features/products/api'
import type { ProductListItem } from '@/features/products/types'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { useDebouncedValue } from '@/hooks/useDebouncedValue'
import { useFocusId } from '@/hooks/useFocusId'
import { useSyncedListSelection } from '@/hooks/useSyncedListSelection'
import { getErrorMessage, isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { formatMoney } from '@/lib/format'

const createProductSchema = z.object({
  sku: z
    .string()
    .trim()
    .min(1, 'SKU jest wymagane.')
    .max(64)
    .regex(/^[A-Za-z0-9-]+$/, 'Dozwolone litery, cyfry i myślniki.'),
  name: z.string().trim().min(1, 'Nazwa jest wymagana.').max(200),
  productCategoryIds: z
    .array(z.guid())
    .min(1, 'Wybierz co najmniej jedną kategorię.')
    .max(8, 'Produkt może mieć co najwyżej 8 kategorii.'),
  unitPrice: z
    .number({ error: 'Cena musi być liczbą.' })
    .min(0, 'Cena nie może być ujemna.')
    .max(1_000_000),
  weightKg: z
    .number({ error: 'Waga musi być liczbą.' })
    .gt(0, 'Waga musi być większa od zera.')
    .max(1_000),
  isActive: z.boolean(),
})

type CreateProductFormValues = z.infer<typeof createProductSchema>

function CategoryBadges({ categories }: { categories: ProductListItem['categories'] }) {
  if (categories.length === 0) {
    return <span className="text-muted-foreground">-</span>
  }
  const visible = categories.slice(0, 3)
  const extra = categories.length - visible.length
  return (
    <div className="flex flex-wrap gap-1">
      {visible.map((category) => (
        <Badge key={category.id} variant="secondary">
          {category.name}
        </Badge>
      ))}
      {extra > 0 ? <Badge variant="outline">+{extra}</Badge> : null}
    </div>
  )
}

const activityChips = [
  { id: 'all', label: 'Wszystkie' },
  { id: 'active', label: 'Aktywne' },
  { id: 'inactive', label: 'Nieaktywne' },
]

export function ProductsPage() {
  const queryClient = useQueryClient()
  const { openDiagnostics } = useErrorPresenter()
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [createOpen, setCreateOpen] = useState(false)
  const [editingProductId, setEditingProductId] = useState<string | null>(null)
  const [categoryDialogOpen, setCategoryDialogOpen] = useState(false)
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, 300)
  const [activityFilter, setActivityFilter] = useState('all')
  const [page, setPage] = useState(1)
  const [sorting, setSorting] = useState<SortingState>([{ id: 'sku', desc: false }])
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)
  useFocusId(setSelectedId)

  const sortBy = sorting[0]?.id ?? 'sku'
  const sortDir = sorting[0]?.desc ? 'desc' : 'asc'
  const listQuery = {
    search: debouncedSearch.trim() || undefined,
    isActive:
      activityFilter === 'active' ? true : activityFilter === 'inactive' ? false : undefined,
    page,
    pageSize: 20,
    sortBy,
    sortDir: sortDir as 'asc' | 'desc',
  }

  const productsQuery = useQuery({
    queryKey: ['products', listQuery],
    queryFn: () => fetchProducts(listQuery),
    placeholderData: (previousData) => previousData,
  })
  const products = productsQuery.data?.items ?? []
  const totalCount = productsQuery.data?.totalCount ?? 0

  const categoriesQuery = useQuery({
    queryKey: ['lookups', 'product-categories'],
    queryFn: fetchProductCategoryLookups,
  })

  const form = useForm<CreateProductFormValues>({
    resolver: zodResolver(createProductSchema),
    reValidateMode: 'onChange',
    defaultValues: {
      sku: '',
      name: '',
      productCategoryIds: [],
      unitPrice: 0,
      weightKg: 0.5,
      isActive: true,
    },
  })

  useEffect(() => {
    setPage(1)
  }, [debouncedSearch, activityFilter, sortBy, sortDir])

  useSyncedListSelection(products, selectedId, setSelectedId)

  const isEditMode = editingProductId !== null

  const createMutation = useMutation({
    mutationFn: createProduct,
    meta: { suppressGlobalError: true },
    onSuccess: async (created) => {
      setBannerError(null)
      toast.success(`Dodano ${created.name}`, { description: created.sku })
      await queryClient.invalidateQueries({ queryKey: ['products'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'products'] })
      setSelectedId(created.id)
      setCreateOpen(false)
      form.reset({
        sku: '',
        name: '',
        productCategoryIds: [],
        unitPrice: 0,
        weightKg: 0.5,
        isActive: true,
      })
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

  const updateMutation = useMutation({
    mutationFn: (values: CreateProductFormValues) =>
      updateProduct(editingProductId!, {
        sku: values.sku.trim(),
        name: values.name.trim(),
        productCategoryIds: values.productCategoryIds,
        unitPrice: values.unitPrice,
        weightKg: values.weightKg,
        isActive: values.isActive,
      }),
    meta: { suppressGlobalError: true },
    onSuccess: async (updated) => {
      setBannerError(null)
      toast.success(`Zapisano ${updated.name}`)
      await queryClient.invalidateQueries({ queryKey: ['products'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'products'] })
      setSelectedId(updated.id)
      closeProductForm()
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

  const productColumns = useMemo(() => {
    const helper = createColumnHelper<ProductListItem>()
    return [
      helper.accessor('name', {
        header: 'Produkt',
        cell: (info) => <span className="font-medium">{info.getValue()}</span>,
      }),
      helper.accessor('sku', {
        header: 'SKU',
        cell: (info) => <span className="tabular-nums">{info.getValue()}</span>,
      }),
      helper.accessor((row) => row.categories.map((c) => c.name).join(', '), {
        id: 'categoryName',
        header: 'Kategorie',
        cell: ({ row }) => <CategoryBadges categories={row.original.categories} />,
      }),
      helper.accessor('unitPrice', {
        header: 'Cena',
        cell: (info) => (
          <span className="block text-right tabular-nums">{formatMoney(info.getValue())}</span>
        ),
      }),
      helper.accessor('isActive', {
        header: 'Status',
        enableSorting: false,
        cell: (info) => (
          <Badge variant={info.getValue() ? 'secondary' : 'outline'}>
            {info.getValue() ? 'Aktywny' : 'Nieaktywny'}
          </Badge>
        ),
      }),
      helper.display({
        id: 'actions',
        header: '',
        enableSorting: false,
        cell: ({ row }) => (
          <DropdownMenu>
            <DropdownMenuTrigger asChild>
              <Button
                type="button"
                variant="ghost"
                size="icon-xs"
                onClick={(e) => e.stopPropagation()}
                aria-label="Akcje wiersza"
              >
                <MoreHorizontal className="size-4" />
              </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end" onClick={(e) => e.stopPropagation()}>
              <DropdownMenuItem onClick={() => setSelectedId(row.original.id)}>
                Otwórz szczegóły
              </DropdownMenuItem>
              <DropdownMenuItem
                onClick={() => {
                  setSelectedId(row.original.id)
                  openEdit(row.original)
                }}
              >
                Edytuj
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        ),
      }),
    ]
  }, [])

  const selected = products.find((p) => p.id === selectedId) ?? null
  const categoryOptions = (categoriesQuery.data ?? []).map((c) => ({
    value: c.id,
    label: `${c.name} (${c.code})`,
  }))

  function closeProductForm() {
    setCreateOpen(false)
    setEditingProductId(null)
    setBannerError(null)
  }

  function openCreate() {
    setEditingProductId(null)
    form.reset({
      sku: '',
      name: '',
      productCategoryIds: [],
      unitPrice: 0,
      weightKg: 0.5,
      isActive: true,
    })
    setBannerError(null)
    setCreateOpen(true)
  }

  function openEdit(product: ProductListItem) {
    setEditingProductId(product.id)
    form.reset({
      sku: product.sku,
      name: product.name,
      productCategoryIds: product.categories.map((c) => c.id),
      unitPrice: product.unitPrice,
      weightKg: product.weightKg,
      isActive: product.isActive,
    })
    setBannerError(null)
    setCreateOpen(true)
  }

  const savePending = createMutation.isPending || updateMutation.isPending

  return (
    <div className="grid gap-5">
      <PageHeader
        title="Produkty"
        description="Katalog SKU - cena, waga i kategorie do zamówień."
        actions={
          <Button type="button" size="sm" onClick={openCreate}>
            <Plus className="size-4" />
            Nowy produkt
          </Button>
        }
      />

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.2fr)_minmax(17rem,0.8fr)]">
        <Card className="overflow-hidden py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <ListToolbar
              query={search}
              onQueryChange={setSearch}
              placeholder="SKU, nazwa, kategoria…"
              chips={activityChips}
              activeChipId={activityFilter}
              onChipChange={setActivityFilter}
              countLabel={`${totalCount}`}
              isFetching={productsQuery.isFetching}
            />
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {productsQuery.isLoading ? <TableListSkeleton columns={6} rows={20} variant="products" /> : null}
            {productsQuery.isError ? (
              <div className="p-4">
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać produktów</AlertTitle>
                  <AlertDescription>
                    {getErrorMessage(productsQuery.error)}
                  </AlertDescription>
                </Alert>
              </div>
            ) : null}
            {!productsQuery.isLoading && !productsQuery.isError ? (
              <EntityDataTable
                columns={productColumns}
                data={products}
                sorting={sorting}
                onSortingChange={setSorting}
                selectedId={selectedId}
                getRowId={(row) => row.id}
                onRowClick={(row) => setSelectedId(row.id)}
                empty={
                  <div className="p-4">
                    <OperationalEmptyState
                      icon={<Boxes />}
                      title={
                        search || activityFilter !== 'all'
                          ? 'Brak wyników dla filtrów'
                          : 'Brak produktów'
                      }
                      description={
                        search || activityFilter !== 'all'
                          ? 'Zmień filtr albo wyczyść wyszukiwanie.'
                          : 'Dodaj SKU, żeby dało się składać zamówienia.'
                      }
                      action={
                        <Button type="button" size="sm" onClick={openCreate}>
                          Nowy produkt
                        </Button>
                      }
                    />
                  </div>
                }
              />
            ) : null}
            <PaginationBar
              page={page}
              pageSize={20}
              total={totalCount}
              onPageChange={setPage}
              hasActiveFilters={!!search || activityFilter !== 'all'}
              onClearFilters={() => {
                setSearch('')
                setActivityFilter('all')
              }}
            />
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="border-b [.border-b]:pb-3">
            <CardTitle>Szczegóły</CardTitle>
          </CardHeader>
          <CardContent className="pt-4">
            {!selectedId ? (
              <OperationalEmptyState
                icon={<Boxes />}
                title="Wybierz produkt"
                description="Kliknij wiersz na liście."
              />
            ) : productsQuery.isLoading ? (
              <DetailPanelSkeleton variant="product" />
            ) : !selected ? (
              <OperationalEmptyState
                icon={<Boxes />}
                title="Wybierz produkt"
                description="Kliknij wiersz na liście."
              />
            ) : (
              <div className="grid gap-3 text-sm">
                <div>
                  <p className="text-lg font-semibold">{selected.name}</p>
                  <p className="text-muted-foreground text-xs tabular-nums">{selected.sku}</p>
                </div>
                <div className="grid grid-cols-2 gap-3">
                  <div>
                    <p className="text-muted-foreground text-xs">Kategorie</p>
                    <CategoryBadges categories={selected.categories} />
                  </div>
                  <div>
                    <p className="text-muted-foreground text-xs">Waga</p>
                    <p className="tabular-nums">{selected.weightKg.toFixed(3)} kg</p>
                  </div>
                  <div>
                    <p className="text-muted-foreground text-xs">Cena</p>
                    <p className="tabular-nums">{formatMoney(selected.unitPrice)}</p>
                  </div>
                  <div>
                    <p className="text-muted-foreground text-xs">Status</p>
                    <Badge variant={selected.isActive ? 'secondary' : 'outline'}>
                      {selected.isActive ? 'Aktywny' : 'Nieaktywny'}
                    </Badge>
                  </div>
                </div>
                <Button
                  type="button"
                  size="sm"
                  variant="outline"
                  className="w-fit"
                  onClick={() => openEdit(selected)}
                >
                  Edytuj
                </Button>
              </div>
            )}
          </CardContent>
        </Card>
      </div>

      <Dialog
        open={createOpen}
        onOpenChange={(next) => {
          if (!next) closeProductForm()
        }}
      >
        <DialogContent className="flex max-h-[min(92vh,40rem)] w-full flex-col gap-0 overflow-hidden p-0 sm:max-w-lg">
          <DialogHeader className="border-border gap-1 border-b px-4 py-3 pr-12">
            <DialogTitle>{isEditMode ? 'Edytuj produkt' : 'Nowy produkt'}</DialogTitle>
            <DialogDescription>
              {isEditMode
                ? 'Zaktualizuj dane SKU w katalogu.'
                : 'Podaj realny kod SKU z katalogu magazynowego.'}
            </DialogDescription>
          </DialogHeader>
          <form
            className="flex min-h-0 flex-1 flex-col"
            onSubmit={form.handleSubmit((values) =>
              isEditMode ? updateMutation.mutate(values) : createMutation.mutate(values),
            )}
          >
            <div className="grid flex-1 gap-4 overflow-y-auto px-4 py-3">
              {bannerError ? (
                <Alert variant="destructive">
                  <AlertTitle>{bannerError.title}</AlertTitle>
                  <AlertDescription>{bannerError.detail}</AlertDescription>
                </Alert>
              ) : null}
              <div className="grid gap-2">
                <Label htmlFor="sku">SKU</Label>
                <Input id="sku" placeholder="np. RTR-AX1800" {...form.register('sku')} />
                {form.formState.errors.sku ? (
                  <p className="text-destructive text-xs">{form.formState.errors.sku.message}</p>
                ) : null}
              </div>
              <div className="grid gap-2">
                <Label htmlFor="name">Nazwa</Label>
                <Input id="name" {...form.register('name')} />
                {form.formState.errors.name ? (
                  <p className="text-destructive text-xs">{form.formState.errors.name.message}</p>
                ) : null}
              </div>
              <div className="grid gap-2">
                <div className="flex items-center justify-between gap-2">
                  <Label htmlFor="productCategoryIds">Kategorie</Label>
                  <Button
                    type="button"
                    variant="ghost"
                    size="sm"
                    className="h-7 gap-1.5 px-2 text-xs"
                    onClick={() => setCategoryDialogOpen(true)}
                  >
                    <Tags className="size-3.5" />
                    Nowa kategoria
                  </Button>
                </div>
                <Controller
                  control={form.control}
                  name="productCategoryIds"
                  render={({ field }) => (
                    <MultiSelectCombobox
                      id="productCategoryIds"
                      value={field.value}
                      onChange={field.onChange}
                      onBlur={field.onBlur}
                      options={categoryOptions}
                      placeholder="Wybierz kategorie…"
                      maxSelected={8}
                      invalid={!!form.formState.errors.productCategoryIds}
                    />
                  )}
                />
                {form.formState.errors.productCategoryIds ? (
                  <p className="text-destructive text-xs">
                    {form.formState.errors.productCategoryIds.message}
                  </p>
                ) : null}
              </div>
              <div className="grid gap-3 sm:grid-cols-2">
                <div className="grid gap-2">
                  <Label htmlFor="unitPrice">Cena (PLN)</Label>
                  <Input
                    id="unitPrice"
                    type="number"
                    step="0.01"
                    {...form.register('unitPrice', { valueAsNumber: true })}
                  />
                </div>
                <div className="grid gap-2">
                  <Label htmlFor="weightKg">Waga (kg)</Label>
                  <Input
                    id="weightKg"
                    type="number"
                    step="0.001"
                    {...form.register('weightKg', { valueAsNumber: true })}
                  />
                </div>
              </div>
              <div className="flex items-center justify-between rounded-sm border px-3 py-2">
                <Label htmlFor="isActive">Aktywny w katalogu</Label>
                <Controller
                  control={form.control}
                  name="isActive"
                  render={({ field }) => (
                    <Switch id="isActive" checked={field.value} onCheckedChange={field.onChange} />
                  )}
                />
              </div>
            </div>
            <DialogFooter className="mx-0 mb-0">
              <Button type="button" variant="outline" onClick={() => closeProductForm()}>
                Anuluj
              </Button>
              <Button type="submit" disabled={savePending}>
                {savePending ? 'Zapisywanie…' : isEditMode ? 'Zapisz zmiany' : 'Zapisz produkt'}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      <CreateProductCategoryDialog
        open={categoryDialogOpen}
        onOpenChange={setCategoryDialogOpen}
        onCreated={(category) => {
          const current = form.getValues('productCategoryIds')
          if (!current.includes(category.id) && current.length < 8) {
            form.setValue('productCategoryIds', [...current, category.id], {
              shouldValidate: true,
              shouldDirty: true,
            })
          }
        }}
      />
    </div>
  )
}
