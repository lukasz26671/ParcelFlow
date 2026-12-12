import { useEffect, useMemo, useState } from 'react'
import { Controller, useFieldArray, useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { createColumnHelper, type SortingState } from '@tanstack/react-table'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { MoreHorizontal, Package, Plus, ShoppingCart, Trash2, UserPlus } from 'lucide-react'
import { toast } from 'sonner'
import { CreateCustomerDialog } from '@/components/CreateCustomerDialog'
import { DocumentActivityTimeline } from '@/components/DocumentActivityTimeline'
import { DocumentHeader } from '@/components/DocumentHeader'
import { EntityDataTable, PaginationBar } from '@/components/data-table/EntityDataTable'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { EntityLink } from '@/components/EntityLink'
import { RelatedDocuments } from '@/components/RelatedDocuments'
import { ListToolbar } from '@/components/ListToolbar'
import { LookupCombobox } from '@/components/LookupCombobox'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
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
import { Label } from '@/components/ui/label'
import { Input } from '@/components/ui/input'
import { DetailPanelSkeleton, TableListSkeleton } from '@/components/skeletons'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import { Textarea } from '@/components/ui/textarea'
import {
  createOrder,
  fetchCustomerLookups,
  fetchOrder,
  fetchOrders,
  fetchProductLookups,
} from '@/features/orders/api'
import type { OrderListItem } from '@/features/orders/types'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { useDebouncedValue } from '@/hooks/useDebouncedValue'
import { useFocusId } from '@/hooks/useFocusId'
import { useSyncedListSelection } from '@/hooks/useSyncedListSelection'
import { isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { formatDateTime, formatMoney } from '@/lib/format'
import { cn } from '@/lib/utils'
import { canPackOrder } from '@/lib/workflow'
import { Link } from '@tanstack/react-router'

const createOrderSchema = z.object({
  customerId: z.guid({ error: 'Wybierz klienta.' }),
  notes: z.string().max(1024).optional(),
  items: z
    .array(
      z.object({
        productId: z.guid({ error: 'Wybierz produkt.' }),
        quantity: z
          .number({ error: 'Ilość musi być liczbą.' })
          .int('Ilość musi być liczbą całkowitą.')
          .min(1, 'Ilość musi być większa od zera.')
          .max(10000, 'Ilość może wynosić co najwyżej 10000.'),
      }),
    )
    .min(1, 'Dodaj co najmniej jedną pozycję.'),
})

type CreateOrderFormValues = z.infer<typeof createOrderSchema>

const statusChips = [
  { id: 'all', label: 'Wszystkie' },
  { id: 'Received', label: 'Przyjęte' },
  { id: 'Packing', label: 'W pakowaniu' },
  { id: 'Packed', label: 'Spakowane' },
  { id: 'Shipped', label: 'Wysłane' },
]

export function OrdersPage() {
  const queryClient = useQueryClient()
  const { openDiagnostics } = useErrorPresenter()
  const [selectedOrderId, setSelectedOrderId] = useState<string | null>(null)
  const [createOpen, setCreateOpen] = useState(false)
  const [customerDialogOpen, setCustomerDialogOpen] = useState(false)
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, 300)
  const [statusFilter, setStatusFilter] = useState('all')
  const [page, setPage] = useState(1)
  const [sorting, setSorting] = useState<SortingState>([
    { id: 'orderedAtUtc', desc: true },
  ])
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)
  useFocusId(setSelectedOrderId)

  const sortBy = sorting[0]?.id ?? 'orderedAtUtc'
  const sortDir = sorting[0]?.desc ? 'desc' : 'asc'
  const listQuery = {
    search: debouncedSearch.trim() || undefined,
    status: statusFilter === 'all' ? undefined : statusFilter,
    page,
    pageSize: 20,
    sortBy,
    sortDir: sortDir as 'asc' | 'desc',
  }

  const ordersQuery = useQuery({
    queryKey: ['orders', listQuery],
    queryFn: () => fetchOrders(listQuery),
  })
  const orders = ordersQuery.data?.items ?? []
  const totalCount = ordersQuery.data?.totalCount ?? 0
  const customersQuery = useQuery({
    queryKey: ['lookups', 'customers'],
    queryFn: fetchCustomerLookups,
  })
  const productsQuery = useQuery({
    queryKey: ['lookups', 'products'],
    queryFn: fetchProductLookups,
  })
  const detailQuery = useQuery({
    queryKey: ['orders', selectedOrderId],
    queryFn: () => fetchOrder(selectedOrderId!),
    enabled: !!selectedOrderId,
  })

  const form = useForm<CreateOrderFormValues>({
    resolver: zodResolver(createOrderSchema),
    reValidateMode: 'onChange',
    defaultValues: {
      customerId: '',
      notes: '',
      items: [{ productId: '', quantity: 1 }],
    },
  })

  const { fields, append, remove } = useFieldArray({
    control: form.control,
    name: 'items',
  })

  useEffect(() => {
    setPage(1)
  }, [debouncedSearch, statusFilter, sortBy, sortDir])

  useSyncedListSelection(orders, selectedOrderId, setSelectedOrderId)

  const createMutation = useMutation({
    mutationFn: createOrder,
    meta: { suppressGlobalError: true },
    onSuccess: async (created) => {
      setBannerError(null)
      toast.success(`Zapisano ${created.orderNumber}`, {
        description: formatMoney(created.totalAmount),
      })
      form.reset({ customerId: '', notes: '', items: [{ productId: '', quantity: 1 }] })
      setCreateOpen(false)
      setSelectedOrderId(created.id)
      await queryClient.invalidateQueries({ queryKey: ['orders'] })
      await queryClient.invalidateQueries({ queryKey: ['dashboard'] })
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

  const productMap = useMemo(() => {
    const map = new Map<string, number>()
    for (const product of productsQuery.data ?? []) {
      map.set(product.id, product.unitPrice)
    }
    return map
  }, [productsQuery.data])

  const customerOptions = useMemo(
    () =>
      (customersQuery.data ?? []).map((customer) => ({
        value: customer.id,
        label: `${customer.name} (${customer.code})`,
      })),
    [customersQuery.data],
  )

  const productOptions = useMemo(
    () =>
      (productsQuery.data ?? []).map((product) => ({
        value: product.id,
        label: `${product.name} · ${product.sku} · ${formatMoney(product.unitPrice)}`,
      })),
    [productsQuery.data],
  )

  const orderColumns = useMemo(() => {
    const helper = createColumnHelper<OrderListItem>()
    return [
      helper.accessor('orderNumber', {
        header: 'Numer',
        cell: (info) => <span className="font-medium tabular-nums">{info.getValue()}</span>,
      }),
      helper.accessor('customerName', { header: 'Klient' }),
      helper.accessor('status', {
        header: 'Status',
        cell: (info) => <StatusBadge status={info.getValue()} />,
      }),
      helper.accessor('orderedAtUtc', {
        header: 'Data',
        cell: (info) => (
          <span className="text-muted-foreground">{formatDateTime(info.getValue())}</span>
        ),
      }),
      helper.accessor('totalAmount', {
        header: 'Wartość',
        cell: (info) => (
          <span className="block text-right tabular-nums">{formatMoney(info.getValue())}</span>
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
              <DropdownMenuItem onClick={() => setSelectedOrderId(row.original.id)}>
                Otwórz szczegóły
              </DropdownMenuItem>
              {canPackOrder(row.original.status) ? (
                <DropdownMenuItem asChild>
                  <Link to="/packing">Spakuj</Link>
                </DropdownMenuItem>
              ) : null}
            </DropdownMenuContent>
          </DropdownMenu>
        ),
      }),
    ]
  }, [])

  const estimatedTotal = form.watch('items').reduce((sum, item) => {
    const price = productMap.get(item.productId)
    if (price == null || !item.quantity) return sum
    return sum + price * Number(item.quantity)
  }, 0)

  return (
    <div className="grid gap-5">
      <PageHeader
        title="Zamówienia"
        description="Przyjmij zamówienie, sprawdź pozycje, przejdź do pakowania."
        actions={
          <Button type="button" size="sm" onClick={() => setCreateOpen(true)}>
            <Plus className="size-4" />
            Nowe zamówienie
          </Button>
        }
      />

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.2fr)_minmax(17rem,0.8fr)]">
        <Card className="overflow-hidden py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <ListToolbar
              query={search}
              onQueryChange={setSearch}
              placeholder="Numer lub klient…"
              chips={statusChips}
              activeChipId={statusFilter}
              onChipChange={setStatusFilter}
              countLabel={`${totalCount}`}
            />
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {ordersQuery.isLoading ? <TableListSkeleton columns={6} rows={7} /> : null}
            {ordersQuery.isError ? (
              <div className="p-4">
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać zamówień</AlertTitle>
                  <AlertDescription>
                    {ordersQuery.error instanceof Error
                      ? ordersQuery.error.message
                      : 'Nieznany błąd.'}
                  </AlertDescription>
                </Alert>
              </div>
            ) : null}
            {!ordersQuery.isLoading && !ordersQuery.isError ? (
              <EntityDataTable
                columns={orderColumns}
                data={orders}
                sorting={sorting}
                onSortingChange={setSorting}
                selectedId={selectedOrderId}
                getRowId={(row) => row.id}
                onRowClick={(row) => setSelectedOrderId(row.id)}
                empty={
                  <div className="p-4">
                    <OperationalEmptyState
                      icon={<ShoppingCart />}
                      title={
                        search || statusFilter !== 'all'
                          ? 'Brak wyników dla filtrów'
                          : 'Brak zamówień'
                      }
                      description={
                        search || statusFilter !== 'all'
                          ? 'Zmień filtr albo wyczyść wyszukiwanie.'
                          : 'Dodaj pierwsze zamówienie, żeby zacząć pracę.'
                      }
                      action={
                        <Button type="button" size="sm" onClick={() => setCreateOpen(true)}>
                          Nowe zamówienie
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
              hasActiveFilters={!!search || statusFilter !== 'all'}
              onClearFilters={() => {
                setSearch('')
                setStatusFilter('all')
              }}
            />
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="border-b [.border-b]:pb-3">
            <CardTitle>Szczegóły</CardTitle>
          </CardHeader>
          <CardContent className="pt-4">
            {!selectedOrderId ? (
              <OperationalEmptyState
                icon={<ShoppingCart />}
                title="Wybierz zamówienie"
                description="Kliknij wiersz na liście."
              />
            ) : detailQuery.isLoading ? (
              <DetailPanelSkeleton />
            ) : detailQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Nie znaleziono zamówienia</AlertTitle>
                <AlertDescription>
                  {isApiProblemError(detailQuery.error)
                    ? (detailQuery.error.problem.detail ?? detailQuery.error.message)
                    : detailQuery.error instanceof Error
                      ? detailQuery.error.message
                      : 'Nieznany błąd.'}
                </AlertDescription>
              </Alert>
            ) : detailQuery.data ? (
              <div className="grid gap-4 text-sm">
                <DocumentHeader
                  documentType="Zamówienie"
                  number={detailQuery.data.orderNumber}
                  status={detailQuery.data.status}
                  meta={formatDateTime(detailQuery.data.orderedAtUtc)}
                  primaryAction={
                    canPackOrder(detailQuery.data.status) ? (
                      <Button asChild size="sm">
                        <Link to="/packing">
                          <Package className="size-4" />
                          Spakuj
                        </Link>
                      </Button>
                    ) : undefined
                  }
                />
                <dl className="grid gap-3 sm:grid-cols-2">
                  <div>
                    <dt className="text-muted-foreground text-xs">Klient</dt>
                    <dd>
                      <EntityLink kind="customers" id={detailQuery.data.customerId}>
                        {detailQuery.data.customerName}
                      </EntityLink>
                    </dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Suma</dt>
                    <dd className="font-semibold tabular-nums">
                      {formatMoney(detailQuery.data.totalAmount)}
                    </dd>
                  </div>
                  {detailQuery.data.notes ? (
                    <div className="sm:col-span-2">
                      <dt className="text-muted-foreground text-xs">Notatki</dt>
                      <dd>{detailQuery.data.notes}</dd>
                    </div>
                  ) : null}
                </dl>
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Produkt</TableHead>
                      <TableHead>Ilość</TableHead>
                      <TableHead className="text-right">Wartość</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {detailQuery.data.items.map((item) => (
                      <TableRow key={item.id}>
                        <TableCell>
                          <div>{item.productName}</div>
                          <div className="text-muted-foreground text-xs tabular-nums">
                            <EntityLink kind="products" id={item.productId}>
                              {item.productSku}
                            </EntityLink>
                          </div>
                        </TableCell>
                        <TableCell className="tabular-nums">{item.quantity}</TableCell>
                        <TableCell className="text-right tabular-nums">
                          {formatMoney(item.lineTotal)}
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
                <RelatedDocuments packages={detailQuery.data.packages ?? []} />
                <DocumentActivityTimeline
                  entityType="Order"
                  entityId={detailQuery.data.id}
                />
              </div>
            ) : null}
          </CardContent>
        </Card>
      </div>

      <Dialog
        open={createOpen}
        onOpenChange={(next) => {
          setCreateOpen(next)
          if (!next) setBannerError(null)
        }}
      >
        <DialogContent className="flex max-h-[min(92vh,44rem)] w-full flex-col gap-0 overflow-hidden p-0 sm:max-w-2xl">
          <DialogHeader className="border-border gap-1 border-b px-4 py-3 pr-12">
            <DialogTitle>Nowe zamówienie</DialogTitle>
            <DialogDescription>
              Numer nadamy automatycznie po zapisie. Wybierz klienta i pozycje.
            </DialogDescription>
          </DialogHeader>
          <form
            className="flex min-h-0 flex-1 flex-col"
            onSubmit={form.handleSubmit((values) => {
              setBannerError(null)
              createMutation.mutate({
                customerId: values.customerId,
                notes: values.notes?.trim() || null,
                items: values.items.map((item) => ({
                  productId: item.productId,
                  quantity: Number(item.quantity),
                })),
              })
            })}
          >
            <div className="grid flex-1 gap-4 overflow-y-auto px-4 py-3">
              {bannerError ? (
                <Alert variant="destructive">
                  <AlertTitle>{bannerError.title}</AlertTitle>
                  <AlertDescription>{bannerError.detail}</AlertDescription>
                </Alert>
              ) : null}
              <div className="grid gap-2">
                <div className="flex items-center justify-between gap-2">
                  <Label htmlFor="customerId">Klient</Label>
                  <Button
                    type="button"
                    variant="ghost"
                    size="sm"
                    className="h-7 gap-1.5 px-2 text-xs"
                    onClick={() => setCustomerDialogOpen(true)}
                  >
                    <UserPlus className="size-3.5" />
                    Nowy klient
                  </Button>
                </div>
                <Controller
                  control={form.control}
                  name="customerId"
                  render={({ field, fieldState }) => (
                    <LookupCombobox
                      id="customerId"
                      value={field.value}
                      onChange={field.onChange}
                      onBlur={field.onBlur}
                      options={customerOptions}
                      placeholder="Szukaj klienta…"
                      emptyText="Nie znaleziono klienta."
                      invalid={!!fieldState.error}
                    />
                  )}
                />
                {form.formState.errors.customerId ? (
                  <p className="text-destructive text-xs">
                    {form.formState.errors.customerId.message}
                  </p>
                ) : null}
              </div>
              <div className="grid gap-2">
                <Label htmlFor="notes">Notatki</Label>
                <Textarea id="notes" rows={2} {...form.register('notes')} />
              </div>
              <div className="grid gap-3">
                <div className="flex items-center justify-between gap-2">
                  <Label>Pozycje</Label>
                  <Button
                    type="button"
                    variant="outline"
                    size="sm"
                    onClick={() => append({ productId: '', quantity: 1 })}
                  >
                    <Plus className="size-4" />
                    Dodaj
                  </Button>
                </div>
                {fields.map((field, index) => (
                  <div
                    key={field.id}
                    className={cn(
                      'border-border grid gap-3 rounded-xl border p-3 sm:grid-cols-[1fr_6rem_auto]',
                    )}
                  >
                    <div className="grid gap-2">
                      <Label>Produkt</Label>
                      <Controller
                        control={form.control}
                        name={`items.${index}.productId`}
                        render={({ field: itemField, fieldState }) => (
                          <LookupCombobox
                            value={itemField.value}
                            onChange={itemField.onChange}
                            onBlur={itemField.onBlur}
                            options={productOptions}
                            placeholder="Szukaj produktu…"
                            invalid={!!fieldState.error}
                          />
                        )}
                      />
                    </div>
                    <div className="grid gap-2">
                      <Label>Ilość</Label>
                      <Input
                        type="number"
                        min={1}
                        {...form.register(`items.${index}.quantity`, { valueAsNumber: true })}
                      />
                    </div>
                    <div className="flex items-end">
                      <Button
                        type="button"
                        variant="ghost"
                        size="icon"
                        disabled={fields.length === 1}
                        onClick={() => remove(index)}
                        aria-label="Usuń pozycję"
                      >
                        <Trash2 className="size-4" />
                      </Button>
                    </div>
                  </div>
                ))}
              </div>
            </div>
            <DialogFooter className="mx-0 mb-0 sm:justify-between">
              <p className="text-muted-foreground text-sm">
                Suma:{' '}
                <span className="text-foreground font-semibold tabular-nums">
                  {formatMoney(estimatedTotal)}
                </span>
              </p>
              <Button type="submit" disabled={createMutation.isPending}>
                {createMutation.isPending ? 'Zapisywanie…' : 'Zapisz zamówienie'}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      <CreateCustomerDialog
        open={customerDialogOpen}
        onOpenChange={setCustomerDialogOpen}
        onCreated={(customer) => {
          form.setValue('customerId', customer.id, { shouldValidate: true, shouldDirty: true })
        }}
      />
    </div>
  )
}
