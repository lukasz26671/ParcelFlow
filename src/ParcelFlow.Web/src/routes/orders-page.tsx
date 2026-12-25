import { useEffect, useMemo, useRef, useState } from 'react'
import { Controller, useFieldArray, useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { createColumnHelper, type SortingState } from '@tanstack/react-table'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { Barcode, MoreHorizontal, Package, Pencil, Plus, ShoppingCart, Trash2, UserPlus } from 'lucide-react'
import { toast } from 'sonner'
import { CreateCustomerDialog } from '@/components/CreateCustomerDialog'
import { fetchCustomer } from '@/features/customers/api'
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
import { Textarea } from '@/components/ui/textarea'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import {
  createOrder,
  fetchCustomerLookups,
  fetchOrder,
  fetchOrders,
  fetchProductLookups,
  updateOrder,
} from '@/features/orders/api'
import { OrderItemsEditor } from '@/features/orders/order-items-editor'
import { calculateOrderTotals } from '@/features/orders/totals'
import type {
  DiscountType,
  OrderListItem,
  OrderPriority,
  SaleType,
  UpdateOrderPayload,
} from '@/features/orders/types'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { useDebouncedValue } from '@/hooks/useDebouncedValue'
import { useFocusId } from '@/hooks/useFocusId'
import { useSyncedListSelection } from '@/hooks/useSyncedListSelection'
import { getErrorMessage, isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { formatDateTime, formatMoney } from '@/lib/format'
import { isValidPhoneNumber } from '@/lib/phone-number'
import {
  calculateDiscount,
  DISCOUNT_ERROR,
  isValidDiscountValue,
} from '@/features/orders/discount'
import { canPackOrder } from '@/lib/workflow'
import { Link } from '@tanstack/react-router'

const createOrderSchema = z.object({
  customerId: z.guid({ error: 'Wybierz klienta.' }),
  notes: z.string().max(1024).optional(),
  priority: z.enum(['Normal', 'Low', 'High', 'Urgent']),
  saleType: z.enum(['Receipt', 'Invoice', 'Net']),
  requestedDeliveryDate: z.union([z.literal(''), z.iso.date()]),
  discountType: z.enum(['None', 'FixedAmount', 'Percentage']),
  discountValue: z.number().optional(),
  recipientName: z.string().max(200).optional(),
  recipientPhone: z.string().max(64).optional(),
  deliveryAddressLine1: z.string().max(520).optional(),
  deliveryCity: z.string().max(128).optional(),
  deliveryPostalCode: z.string().max(32).optional(),
  deliveryCountry: z.string().max(64).optional(),
  items: z
    .array(
      z.object({
        productId: z.guid({ error: 'Wybierz produkt.' }),
        quantity: z
          .number({ error: 'Ilość musi być liczbą.' })
          .int('Ilość musi być liczbą całkowitą.')
          .min(1, 'Ilość musi być większa od zera.')
          .max(10000, 'Ilość może wynosić co najwyżej 10000.'),
        discountType: z.enum(['None', 'FixedAmount', 'Percentage']),
        discountValue: z.number().optional(),
      }),
    )
    .min(1, 'Dodaj co najmniej jedną pozycję.'),
}).superRefine((values, context) => {
  if (!isValidPhoneNumber(values.recipientPhone, values.deliveryCountry)) {
    context.addIssue({
      code: 'custom',
      path: ['recipientPhone'],
      message: 'Nieprawidłowy numer telefonu odbiorcy.',
    })
  }

  const validateDiscount = (
    type: 'None' | DiscountType,
    value: number | undefined,
    path: Array<string | number>,
  ) => {
    if (type === 'None') return
    if (
      value == null ||
      !Number.isFinite(value) ||
      !isValidDiscountValue(type, value)
    ) {
      context.addIssue({
        code: 'custom',
        path,
        message: DISCOUNT_ERROR,
      })
    }
  }

  validateDiscount(values.discountType, values.discountValue, ['discountValue'])
  values.items.forEach((item, index) => {
    validateDiscount(item.discountType, item.discountValue, ['items', index, 'discountValue'])
  })
})

type CreateOrderFormValues = z.infer<typeof createOrderSchema>

const emptyOrder: CreateOrderFormValues = {
  customerId: '',
  notes: '',
  priority: 'Normal',
  saleType: 'Receipt',
  requestedDeliveryDate: '',
  discountType: 'None',
  discountValue: undefined,
  recipientName: '',
  recipientPhone: '',
  deliveryAddressLine1: '',
  deliveryCity: '',
  deliveryPostalCode: '',
  deliveryCountry: '',
  items: [{ productId: '', quantity: 1, discountType: 'None', discountValue: undefined }],
}

const priorityLabels: Record<OrderPriority, string> = {
  Normal: 'Normalny',
  Low: 'Niski',
  High: 'Wysoki',
  Urgent: 'Pilny',
}

const saleTypeLabels: Record<SaleType, string> = {
  Receipt: 'Paragon',
  Invoice: 'Faktura VAT',
  Net: 'Cena netto',
}

const saleTypeHints: Record<SaleType, string> = {
  Receipt: 'VAT doliczany do cen netto.',
  Invoice: 'Wymaga NIP klienta.',
  Net: 'Bez naliczania VAT.',
}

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
  const [editingOrderId, setEditingOrderId] = useState<string | null>(null)
  const [barcodeInput, setBarcodeInput] = useState('')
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
    placeholderData: (previousData) => previousData,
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
    defaultValues: emptyOrder,
  })
  const customerId = form.watch('customerId')
  const deliveryAutofillRef = useRef<Partial<CreateOrderFormValues> & { customerId?: string }>({})
  const selectedCustomerQuery = useQuery({
    queryKey: ['customers', 'detail', customerId],
    queryFn: () => fetchCustomer(customerId),
    enabled: createOpen && !editingOrderId && !!customerId,
    staleTime: 5 * 60 * 1000,
  })

  useEffect(() => {
    const customer = selectedCustomerQuery.data
    if (editingOrderId || !customer || !customerId) return

    const defaults: Partial<CreateOrderFormValues> = {
      recipientName: customer.contactPerson ?? customer.name,
      recipientPhone: customer.phone ?? '',
      deliveryAddressLine1: customer.addressLine1 ?? '',
      deliveryCity: customer.city ?? '',
      deliveryPostalCode: customer.postalCode ?? '',
      deliveryCountry: customer.country ?? '',
    }
    const previous = deliveryAutofillRef.current

    for (const field of Object.keys(defaults) as Array<keyof typeof defaults>) {
      const currentValue = form.getValues(field) as string | undefined
      const previousValue = previous[field] as string | undefined
      if (!currentValue || currentValue === previousValue) {
        form.setValue(field, defaults[field] ?? '', { shouldDirty: false })
      }
    }

    deliveryAutofillRef.current = { customerId, ...defaults }
  }, [customerId, editingOrderId, form, selectedCustomerQuery.data])

  const { fields, append, remove } = useFieldArray({
    control: form.control,
    name: 'items',
  })

  useEffect(() => {
    setPage(1)
  }, [debouncedSearch, statusFilter, sortBy, sortDir])

  useSyncedListSelection(orders, selectedOrderId, setSelectedOrderId)

  function showSaveError(error: unknown) {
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
    setBannerError({ title: 'Błąd sieci', detail: getErrorMessage(error) })
  }

  const createMutation = useMutation({
    mutationFn: createOrder,
    meta: { suppressGlobalError: true },
    onSuccess: async (created) => {
      setBannerError(null)
      toast.success(`Zapisano ${created.orderNumber}`, {
        description: formatMoney(created.totalAmount),
      })
      form.reset(emptyOrder)
      deliveryAutofillRef.current = {}
      setCreateOpen(false)
      setSelectedOrderId(created.id)
      await queryClient.invalidateQueries({ queryKey: ['orders'] })
      await queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    },
    onError: showSaveError,
  })

  function closeOrderForm() {
    setCreateOpen(false)
    setBannerError(null)
    if (editingOrderId) {
      setEditingOrderId(null)
      form.reset(emptyOrder)
      deliveryAutofillRef.current = {}
    }
  }

  const editMutation = useMutation({
    mutationFn: ({ orderId, payload }: { orderId: string; payload: UpdateOrderPayload }) =>
      updateOrder(orderId, payload),
    meta: { suppressGlobalError: true },
    onSuccess: async (updated) => {
      toast.success(`Zapisano ${updated.orderNumber}`)
      closeOrderForm()
      await queryClient.invalidateQueries({ queryKey: ['orders'] })
      await queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    },
    onError: showSaveError,
  })

  function openOrderEdit() {
    const order = detailQuery.data
    if (!order) return
    setBannerError(null)
    form.reset({
      customerId: order.customerId,
      notes: order.notes ?? '',
      priority: order.priority,
      saleType: order.saleType,
      requestedDeliveryDate: order.requestedDeliveryDate ?? '',
      discountType: order.discountType ?? 'None',
      discountValue: order.discountValue ?? undefined,
      recipientName: order.recipientName ?? order.customerName,
      recipientPhone: order.recipientPhone ?? '',
      deliveryAddressLine1: order.deliveryAddressLine1 ?? '',
      deliveryCity: order.deliveryCity ?? '',
      deliveryPostalCode: order.deliveryPostalCode ?? '',
      deliveryCountry: order.deliveryCountry ?? '',
      items: order.items.map((item) => ({
        productId: item.productId,
        quantity: item.quantity,
        discountType: item.discountType ?? 'None',
        discountValue: item.discountValue ?? undefined,
      })),
    })
    setEditingOrderId(order.id)
    setCreateOpen(true)
  }

  const editedItems = editingOrderId === detailQuery.data?.id ? detailQuery.data?.items : undefined
  const productMap = useMemo(() => {
    const map = new Map<string, { unitPrice: number; vat: number; sku: string; name: string }>()
    for (const product of productsQuery.data ?? []) {
      if (product.isActive) map.set(product.id, product)
    }
    for (const item of editedItems ?? []) {
      map.set(item.productId, {
        unitPrice: item.unitPrice,
        vat: item.vatPercent,
        sku: item.productSku,
        name: item.productName,
      })
    }
    return map
  }, [productsQuery.data, editedItems])

  function addProductByBarcode(rawCode: string) {
    const code = rawCode.trim()
    if (!code) return
    const product = (productsQuery.data ?? []).find(
      (candidate) =>
        candidate.isActive &&
        (candidate.barcode === code || candidate.sku.toLowerCase() === code.toLowerCase()),
    )
    if (!product) {
      toast.error('Nie znaleziono produktu', { description: `Kod „${code}” nie istnieje w aktywnym katalogu.` })
      return
    }
    const currentItems = form.getValues('items')
    const existingIndex = currentItems.findIndex((item) => item.productId === product.id)
    if (existingIndex >= 0) {
      form.setValue(`items.${existingIndex}.quantity`, currentItems[existingIndex].quantity + 1, {
        shouldDirty: true,
        shouldValidate: true,
      })
    } else {
      append({ productId: product.id, quantity: 1, discountType: 'None', discountValue: undefined })
    }
    setBarcodeInput('')
    toast.success(`Dodano ${product.name}`, { description: product.sku })
  }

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
      Array.from(productMap, ([id, product]) => ({
        value: id,
        label: `${product.name} · ${product.sku} · ${formatMoney(product.unitPrice)}`,
      })),
    [productMap],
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
        header: 'Netto',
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

  const saleType = form.watch('saleType')
  const orderDiscountType = form.watch('discountType')
  const totalLines = form.watch('items').flatMap((item) => {
    const product = productMap.get(item.productId)
    if (!product || !item.quantity) return []
    const amount = product.unitPrice * Number(item.quantity)
    const net = amount - calculateDiscount(amount, item.discountType, item.discountValue)
    return [{ net, vatPercent: product.vat }]
  })
  const totals = calculateOrderTotals(
    totalLines,
    calculateDiscount(
      totalLines.reduce((sum, line) => sum + line.net, 0),
      orderDiscountType,
      form.watch('discountValue'),
    ),
    saleType !== 'Net',
  )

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
        <Card className="min-w-0 overflow-hidden py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <ListToolbar
              query={search}
              onQueryChange={setSearch}
              placeholder="Numer lub klienta"
              chips={statusChips}
              activeChipId={statusFilter}
              onChipChange={setStatusFilter}
              countLabel={`${totalCount}`}
              isFetching={ordersQuery.isFetching}
            />
          </CardHeader>
          <CardContent className="flex flex-1 flex-col px-0 pt-0">
            {ordersQuery.isLoading ? <TableListSkeleton columns={6} rows={8} variant="orders" /> : null}
            {ordersQuery.isError ? (
              <div className="p-4">
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać zamówień</AlertTitle>
                  <AlertDescription>
                    {getErrorMessage(ordersQuery.error)}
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
            <div className="mt-auto">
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
            </div>
          </CardContent>
        </Card>

        <Card className="min-w-0 xl:self-start">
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
              <DetailPanelSkeleton variant="order" />
            ) : detailQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Nie znaleziono zamówienia</AlertTitle>
                <AlertDescription>
                  {getErrorMessage(detailQuery.error)}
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
                    <div className="flex flex-wrap gap-2">
                      {detailQuery.data.status !== 'Packed' && detailQuery.data.status !== 'Shipped' &&
                      (detailQuery.data.packages?.length ?? 0) === 0 ? (
                        <Button size="sm" variant="outline" onClick={openOrderEdit}>
                          <Pencil className="size-4" />
                          Edytuj
                        </Button>
                      ) : null}
                      {canPackOrder(detailQuery.data.status) ? (
                        <Button asChild size="sm">
                          <Link to="/packing">
                            <Package className="size-4" />
                            Spakuj
                          </Link>
                        </Button>
                      ) : null}
                    </div>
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
                    <dt className="text-muted-foreground text-xs">Sprzedaż</dt>
                    <dd>{saleTypeLabels[detailQuery.data.saleType]}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Priorytet</dt>
                    <dd>{priorityLabels[detailQuery.data.priority]}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Oczekiwana dostawa</dt>
                    <dd>{detailQuery.data.requestedDeliveryDate ?? '-'}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Odbiorca</dt>
                    <dd>{detailQuery.data.recipientName ?? detailQuery.data.customerName}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Telefon odbiorcy</dt>
                    <dd>{detailQuery.data.recipientPhone ?? '-'}</dd>
                  </div>
                  <div className="sm:col-span-2">
                    <dt className="text-muted-foreground text-xs">Adres dostawy</dt>
                    <dd>
                      {detailQuery.data.deliveryAddressLine1 || '-'}
                    </dd>
                    <dd>
                      {[
                        detailQuery.data.deliveryCity,
                        detailQuery.data.deliveryPostalCode,
                        detailQuery.data.deliveryCountry,
                      ]
                        .filter(Boolean)
                        .join(', ') || '-'}
                    </dd>
                  </div>
                  {detailQuery.data.notes ? (
                    <div className="sm:col-span-2">
                      <dt className="text-muted-foreground text-xs">Notatki</dt>
                      <dd>{detailQuery.data.notes}</dd>
                    </div>
                  ) : null}
                </dl>
                <dl className="border-border grid gap-1.5 rounded-xl border bg-muted/30 px-3 py-2.5 tabular-nums">
                  {detailQuery.data.discountAmount > 0 ? (
                    <div className="flex justify-between gap-3">
                      <dt className="text-muted-foreground">
                        Rabat zamówienia
                        {detailQuery.data.discountType === 'Percentage'
                          ? ` (${detailQuery.data.discountValue}%)`
                          : ''}
                      </dt>
                      <dd>-{formatMoney(detailQuery.data.discountAmount)}</dd>
                    </div>
                  ) : null}
                  <div className="flex justify-between gap-3">
                    <dt className="text-muted-foreground">Netto</dt>
                    <dd>{formatMoney(detailQuery.data.totalAmount)}</dd>
                  </div>
                  <div className="flex justify-between gap-3">
                    <dt className="text-muted-foreground">VAT</dt>
                    <dd>{formatMoney(detailQuery.data.vatAmount)}</dd>
                  </div>
                  <div className="border-border flex justify-between gap-3 border-t pt-1.5 font-semibold">
                    <dt>Do zapłaty</dt>
                    <dd>{formatMoney(detailQuery.data.grossAmount)}</dd>
                  </div>
                </dl>
                <OrderItemsEditor
                  orderId={detailQuery.data.id}
                  items={detailQuery.data.items}
                  canEdit={
                    detailQuery.data.status === 'Received' &&
                    (detailQuery.data.packages?.length ?? 0) === 0
                  }
                />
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
          if (next) setCreateOpen(true)
          else closeOrderForm()
        }}
      >
        <DialogContent className="flex max-h-[min(92vh,52rem)] w-full flex-col gap-0 overflow-hidden p-0 sm:max-w-5xl">
          <DialogHeader className="border-border gap-1 border-b px-4 py-4 pr-12 sm:px-6">
            <DialogTitle>{editingOrderId ? 'Edytuj zamówienie' : 'Nowe zamówienie'}</DialogTitle>
            <DialogDescription>
              {editingOrderId
                ? 'Zmiany zapiszą się po kliknięciu „Zapisz zmiany”. Klienta nie można zmienić.'
                : 'Numer nadamy automatycznie po zapisie. Wybierz klienta i pozycje.'}
            </DialogDescription>
          </DialogHeader>
          <form
            className="flex min-h-0 flex-1 flex-col"
            onSubmit={form.handleSubmit((values) => {
              setBannerError(null)
              const payload = {
                notes: values.notes?.trim() || null,
                priority: values.priority,
                saleType: values.saleType,
                requestedDeliveryDate: values.requestedDeliveryDate || null,
                discountType: values.discountType === 'None' ? null : values.discountType,
                discountValue: values.discountType === 'None' ? null : values.discountValue ?? null,
                recipientName: values.recipientName?.trim() || null,
                recipientPhone: values.recipientPhone?.trim() || null,
                deliveryAddressLine1: values.deliveryAddressLine1?.trim() || null,
                deliveryCity: values.deliveryCity?.trim() || null,
                deliveryPostalCode: values.deliveryPostalCode?.trim() || null,
                deliveryCountry: values.deliveryCountry?.trim() || null,
                items: values.items.map((item) => ({
                  productId: item.productId,
                  quantity: Number(item.quantity),
                  discountType: item.discountType === 'None' ? null : item.discountType,
                  discountValue: item.discountType === 'None' ? null : item.discountValue ?? null,
                })),
              }
              if (editingOrderId) editMutation.mutate({ orderId: editingOrderId, payload })
              else createMutation.mutate({ customerId: values.customerId, ...payload })
            })}
          >
            <div className="grid flex-1 content-start gap-5 overflow-y-auto px-4 py-4 sm:px-6 sm:py-5">
              {bannerError ? (
                <Alert className="w-full" variant="destructive">
                  <AlertTitle>{bannerError.title}</AlertTitle>
                  <AlertDescription>{bannerError.detail}</AlertDescription>
                </Alert>
              ) : null}
              <div className="grid gap-3 md:grid-cols-4">
                <div className="grid content-start gap-2 md:col-span-2">
                  <div className="flex h-4 items-center justify-between gap-2">
                    <Label htmlFor="customerId">Klient</Label>
                    <Button
                      type="button"
                      variant="ghost"
                      size="sm"
                      disabled={!!editingOrderId}
                      className="-mr-2 h-6 gap-1.5 px-2 text-xs"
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
                        disabled={!!editingOrderId}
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
                <div className="grid content-start gap-2">
                  <Label htmlFor="saleType">Sprzedaż</Label>
                  <select
                    id="saleType"
                    className="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm"
                    aria-describedby="saleTypeHint"
                    {...form.register('saleType')}
                  >
                    <option value="Receipt">Paragon</option>
                    <option value="Invoice">Faktura VAT</option>
                    <option value="Net">Cena netto (bez VAT)</option>
                  </select>
                  <p id="saleTypeHint" className="text-muted-foreground text-xs">
                    {saleTypeHints[saleType]}
                  </p>
                </div>
                <div className="grid content-start gap-2">
                  <Label htmlFor="requestedDeliveryDate">Data dostawy</Label>
                  <Input
                    id="requestedDeliveryDate"
                    type="date"
                    {...form.register('requestedDeliveryDate')}
                  />
                  {form.formState.errors.requestedDeliveryDate ? (
                    <p className="text-destructive text-xs">
                      {form.formState.errors.requestedDeliveryDate.message}
                    </p>
                  ) : null}
                </div>
              </div>

              <section className="grid gap-2">
                <div className="flex items-center justify-between gap-2">
                  <h3 className="text-sm font-medium">Pozycje zamówienia</h3>
                  <div className="flex flex-wrap items-center justify-end gap-2">
                    <div className="relative w-56">
                      <Barcode className="text-muted-foreground pointer-events-none absolute top-1/2 left-2.5 size-4 -translate-y-1/2" />
                      <Input
                        value={barcodeInput}
                        onChange={(event) => setBarcodeInput(event.target.value)}
                        onKeyDown={(event) => {
                          if (event.key === 'Enter') {
                            event.preventDefault()
                            addProductByBarcode(barcodeInput)
                          }
                        }}
                        placeholder="Skanuj kod kreskowy…"
                        aria-label="Skanuj kod kreskowy produktu"
                        className="h-8 pl-8"
                      />
                    </div>
                    <Button type="button" variant="outline" size="sm" onClick={() => append({ productId: '', quantity: 1, discountType: 'None', discountValue: undefined })}>
                      <Plus className="size-4" />
                      Dodaj ręcznie
                    </Button>
                  </div>
                </div>
                <p className="text-muted-foreground text-xs">Zeskanuj kod i zatwierdź Enterem. Kolejne skany zwiększają ilość tej samej pozycji.</p>
                <div className="border-border overflow-x-auto rounded-xl border">
                  <Table>
                    <TableHeader>
                      <TableRow>
                        <TableHead className="bg-background sticky left-0 z-20 min-w-56">Produkt</TableHead>
                        <TableHead className="w-20">Ilość</TableHead>
                        <TableHead className="w-24 text-right">Cena netto</TableHead>
                        <TableHead className="w-48">Rabat</TableHead>
                        <TableHead className="w-14 text-right">VAT</TableHead>
                        <TableHead className="w-28 text-right">Netto</TableHead>
                        <TableHead className="w-28 text-right">Brutto</TableHead>
                        <TableHead className="w-10">
                          <span className="sr-only">Akcje</span>
                        </TableHead>
                      </TableRow>
                    </TableHeader>
                    <TableBody>
                      {fields.map((field, index) => {
                        const line = form.watch(`items.${index}`)
                        const product = productMap.get(line?.productId ?? '')
                        const qty = Number(line?.quantity) || 0
                        const amount = product ? product.unitPrice * qty : null
                        const lineNet =
                          amount != null
                            ? amount -
                              calculateDiscount(amount, line.discountType, line.discountValue)
                            : null
                        const vatPercent = saleType === 'Net' ? 0 : product?.vat
                        const lineDiscountType = line?.discountType ?? 'None'
                        return (
                          <TableRow key={field.id} className="align-top">
                            <TableCell className="bg-background sticky left-0 z-10 min-w-56">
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
                            </TableCell>
                            <TableCell>
                              <Input
                                type="number"
                                min={1}
                                aria-label="Ilość"
                                className="h-8"
                                {...form.register(`items.${index}.quantity`, {
                                  valueAsNumber: true,
                                })}
                              />
                            </TableCell>
                            <TableCell className="text-right leading-8 tabular-nums">
                              {product ? formatMoney(product.unitPrice) : '—'}
                            </TableCell>
                            <TableCell>
                              <div className="flex gap-1.5">
                                <select
                                  aria-label="Typ rabatu pozycji"
                                  className="h-8 w-20 shrink-0 rounded-lg border border-input bg-transparent px-2 text-sm"
                                  {...form.register(`items.${index}.discountType`)}
                                >
                                  <option value="None">Brak</option>
                                  <option value="FixedAmount">PLN</option>
                                  <option value="Percentage">%</option>
                                </select>
                                {lineDiscountType !== 'None' ? (
                                  <Input
                                    type="number"
                                    min={lineDiscountType === 'Percentage' ? 1 : 0}
                                    max={lineDiscountType === 'Percentage' ? 100 : undefined}
                                    step={lineDiscountType === 'Percentage' ? 0.1 : 0.01}
                                    aria-label="Wartość rabatu pozycji"
                                    className="h-8 min-w-0"
                                    {...form.register(`items.${index}.discountValue`, {
                                      setValueAs: (value) =>
                                        value === '' ? undefined : Number(value),
                                    })}
                                  />
                                ) : null}
                              </div>
                              {form.formState.errors.items?.[index]?.discountValue ? (
                                <p className="text-destructive mt-1 text-xs whitespace-normal">
                                  {form.formState.errors.items[index]?.discountValue?.message}
                                </p>
                              ) : null}
                            </TableCell>
                            <TableCell className="text-right leading-8 tabular-nums">
                              {vatPercent != null ? `${vatPercent}%` : '—'}
                            </TableCell>
                            <TableCell className="text-right leading-8 tabular-nums">
                              {lineNet != null ? formatMoney(lineNet) : '—'}
                            </TableCell>
                            <TableCell className="text-right leading-8 font-medium tabular-nums">
                              {lineNet != null && vatPercent != null
                                ? formatMoney(lineNet * (1 + vatPercent / 100))
                                : '—'}
                            </TableCell>
                            <TableCell>
                              <Button
                                type="button"
                                variant="ghost"
                                size="icon-sm"
                                disabled={fields.length === 1}
                                onClick={() => remove(index)}
                                aria-label="Usuń pozycję"
                              >
                                <Trash2 className="size-4" />
                              </Button>
                            </TableCell>
                          </TableRow>
                        )
                      })}
                    </TableBody>
                  </Table>
                </div>
                {form.formState.errors.items?.message ? (
                  <p className="text-destructive text-xs">{form.formState.errors.items.message}</p>
                ) : null}
              </section>

              <div className="grid gap-x-3 gap-y-5 md:grid-cols-2">
                <section className="grid content-start gap-3">
                  <h3 className="text-sm font-medium">Dostawa</h3>
                  <div className="grid gap-3 sm:grid-cols-2">
                    <div className="grid content-start gap-2">
                      <Label htmlFor="recipientName">Odbiorca</Label>
                      <Input id="recipientName" maxLength={200} {...form.register('recipientName')} />
                    </div>
                    <div className="grid content-start gap-2">
                      <Label htmlFor="recipientPhone">Telefon</Label>
                      <Input
                        id="recipientPhone"
                        maxLength={64}
                        type="tel"
                        autoComplete="tel"
                        {...form.register('recipientPhone')}
                      />
                      {form.formState.errors.recipientPhone ? (
                        <p className="text-destructive text-xs">
                          {form.formState.errors.recipientPhone.message}
                        </p>
                      ) : null}
                    </div>
                  </div>
                  <div className="grid gap-2">
                    <Label htmlFor="deliveryAddressLine1">Adres</Label>
                    <Input
                      id="deliveryAddressLine1"
                      maxLength={520}
                      {...form.register('deliveryAddressLine1')}
                    />
                  </div>
                  <div className="grid gap-3 sm:grid-cols-[8rem_minmax(0,1fr)_minmax(0,1fr)]">
                    <div className="grid gap-2">
                      <Label htmlFor="deliveryPostalCode">Kod pocztowy</Label>
                      <Input
                        id="deliveryPostalCode"
                        maxLength={32}
                        {...form.register('deliveryPostalCode')}
                      />
                    </div>
                    <div className="grid gap-2">
                      <Label htmlFor="deliveryCity">Miasto</Label>
                      <Input id="deliveryCity" maxLength={128} {...form.register('deliveryCity')} />
                    </div>
                    <div className="grid gap-2">
                      <Label htmlFor="deliveryCountry">Kraj</Label>
                      <Input id="deliveryCountry" maxLength={64} {...form.register('deliveryCountry')} />
                    </div>
                  </div>
                </section>
                <section className="grid grid-rows-[auto_auto_1fr] gap-3">
                  <h3 className="text-sm font-medium">Warunki</h3>
                  <div className="grid gap-3 sm:grid-cols-2">
                    <div className="grid content-start gap-2">
                      <Label htmlFor="priority">Priorytet</Label>
                      <select
                        id="priority"
                        className="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm"
                        {...form.register('priority')}
                      >
                        <option value="Low">Niski</option>
                        <option value="Normal">Normalny</option>
                        <option value="High">Wysoki</option>
                        <option value="Urgent">Pilny</option>
                      </select>
                    </div>
                    <div className="grid content-start gap-2">
                      <Label htmlFor="orderDiscountType">Rabat na zamówienie</Label>
                      <div className="flex gap-1.5">
                        <select
                          id="orderDiscountType"
                          className="h-8 w-full min-w-0 rounded-lg border border-input bg-transparent px-2.5 text-sm"
                          {...form.register('discountType')}
                        >
                          <option value="None">Brak</option>
                          <option value="FixedAmount">PLN</option>
                          <option value="Percentage">%</option>
                        </select>
                        {orderDiscountType !== 'None' ? (
                          <Input
                            type="number"
                            min={orderDiscountType === 'Percentage' ? 1 : 0}
                            max={orderDiscountType === 'Percentage' ? 100 : undefined}
                            step={orderDiscountType === 'Percentage' ? 0.1 : 0.01}
                            aria-label="Wartość rabatu na zamówienie"
                            className="h-8 min-w-0"
                            {...form.register('discountValue', {
                              setValueAs: (value) => (value === '' ? undefined : Number(value)),
                            })}
                          />
                        ) : null}
                      </div>
                      {form.formState.errors.discountValue ? (
                        <p className="text-destructive text-xs">
                          {form.formState.errors.discountValue.message}
                        </p>
                      ) : null}
                    </div>
                  </div>
                  <div className="grid grid-rows-[auto_1fr] gap-2">
                    <Label htmlFor="notes">Notatki</Label>
                    <Textarea id="notes" className="h-full resize-none" rows={3} {...form.register('notes')} />
                  </div>
                </section>
              </div>
            </div>
            <DialogFooter className="mx-0 mb-0 sm:items-center sm:justify-between sm:px-6">
              <dl className="flex flex-wrap items-baseline gap-x-5 gap-y-1 tabular-nums" aria-live="polite">
                <div className="flex items-baseline gap-1.5">
                  <dt className="text-muted-foreground text-xs">Netto</dt>
                  <dd>{formatMoney(totals.net)}</dd>
                </div>
                <div className="flex items-baseline gap-1.5">
                  <dt className="text-muted-foreground text-xs">VAT</dt>
                  <dd>{formatMoney(totals.vat)}</dd>
                </div>
                <div className="flex items-baseline gap-1.5">
                  <dt className="text-muted-foreground text-xs">Do zapłaty</dt>
                  <dd className="text-lg font-semibold">{formatMoney(totals.gross)}</dd>
                </div>
              </dl>
              <div className="flex flex-col-reverse gap-2 sm:flex-row">
                <Button type="button" variant="outline" onClick={closeOrderForm}>
                  Anuluj
                </Button>
                <Button type="submit" disabled={createMutation.isPending || editMutation.isPending}>
                  {createMutation.isPending || editMutation.isPending
                    ? 'Zapisywanie…'
                    : editingOrderId
                      ? 'Zapisz zmiany'
                      : 'Zapisz zamówienie'}
                </Button>
              </div>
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
