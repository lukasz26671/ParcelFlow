import { useEffect, useMemo, useState } from 'react'
import { Link } from '@tanstack/react-router'
import { Controller, useFieldArray, useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { createColumnHelper, type SortingState } from '@tanstack/react-table'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { MoreHorizontal, Package, Plus, Trash2 } from 'lucide-react'
import { toast } from 'sonner'
import { DocumentActivityTimeline } from '@/components/DocumentActivityTimeline'
import { DocumentHeader } from '@/components/DocumentHeader'
import { EntityDataTable, PaginationBar } from '@/components/data-table/EntityDataTable'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { EntityLink } from '@/components/EntityLink'
import { PackageLabelActions } from '@/components/PackageLabelActions'
import { ListToolbar } from '@/components/ListToolbar'
import { LookupCombobox } from '@/components/LookupCombobox'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { useDebouncedValue } from '@/hooks/useDebouncedValue'
import { useFocusId } from '@/hooks/useFocusId'
import { useSyncedListSelection } from '@/hooks/useSyncedListSelection'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { DetailPanelSkeleton, TableListSkeleton } from '@/components/skeletons'
import {
  Sheet,
  SheetContent,
  SheetDescription,
  SheetFooter,
  SheetHeader,
  SheetTitle,
} from '@/components/ui/sheet'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import {
  createPackage,
  fetchEmployeeLookups,
  fetchPackage,
  fetchPackages,
  fetchPackageTypeLookups,
  fetchPackingStationLookups,
} from '@/features/packages/api'
import type { PackageListItem } from '@/features/packages/types'
import { fetchOrders, fetchOrder } from '@/features/orders/api'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { formatDateTime } from '@/lib/format'
import { statusLabel } from '@/lib/status'
import { canPackOrder } from '@/lib/workflow'

const createPackageSchema = z.object({
  orderId: z.guid({ error: 'Wybierz zamówienie.' }),
  packageTypeId: z.guid({ error: 'Wybierz typ paczki.' }),
  packingStationId: z.guid({ error: 'Wybierz stanowisko.' }),
  packedByEmployeeId: z.guid({ error: 'Wybierz pracownika.' }),
  weightKg: z
    .number({ error: 'Waga musi być liczbą.' })
    .gt(0, 'Waga musi być większa od zera.')
    .max(1_000),
  items: z
    .array(
      z.object({
        orderItemId: z.guid({ error: 'Wybierz pozycję zamówienia.' }),
        quantity: z.number({ error: 'Ilość musi być liczbą.' }).int().min(1).max(10_000),
      }),
    )
    .min(1, 'Dodaj co najmniej jedną pozycję.'),
})

type CreatePackageFormValues = z.infer<typeof createPackageSchema>

const statusChips = [
  { id: 'all', label: 'Wszystkie' },
  { id: 'Created', label: statusLabel('Created') },
  { id: 'Sorting', label: statusLabel('Sorting') },
  { id: 'ReadyForHandover', label: statusLabel('ReadyForHandover') },
  { id: 'Exception', label: statusLabel('Exception') },
]

export function PackagesPage() {
  const queryClient = useQueryClient()
  const { openDiagnostics } = useErrorPresenter()
  const { hasPermission } = useSession()
  const canPack = hasPermission(Permissions.PackagesPack)
  const canOrders = hasPermission(Permissions.OrdersRead)
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [createOpen, setCreateOpen] = useState(false)
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, 300)
  const [statusFilter, setStatusFilter] = useState('all')
  const [page, setPage] = useState(1)
  const [sorting, setSorting] = useState<SortingState>([{ id: 'packedAtUtc', desc: true }])
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)
  useFocusId(setSelectedId)

  const sortBy = sorting[0]?.id ?? 'packedAtUtc'
  const sortDir = sorting[0]?.desc ? 'desc' : 'asc'
  const listQuery = {
    search: debouncedSearch.trim() || undefined,
    status: statusFilter === 'all' ? undefined : statusFilter,
    page,
    pageSize: 20,
    sortBy,
    sortDir: sortDir as 'asc' | 'desc',
  }

  const packagesQuery = useQuery({
    queryKey: ['packages', listQuery],
    queryFn: () => fetchPackages(listQuery),
  })
  const packages = packagesQuery.data?.items ?? []
  const totalCount = packagesQuery.data?.totalCount ?? 0

  // Packing lookups / orders are only for the create
  const packLookupsEnabled = canPack && createOpen
  const ordersQuery = useQuery({
    queryKey: ['orders'],
    queryFn: () => fetchOrders(),
    enabled: packLookupsEnabled && canOrders,
    meta: { suppressGlobalError: true },
  })
  const typesQuery = useQuery({
    queryKey: ['lookups', 'package-types'],
    queryFn: fetchPackageTypeLookups,
    enabled: packLookupsEnabled,
    meta: { suppressGlobalError: true },
  })
  const stationsQuery = useQuery({
    queryKey: ['lookups', 'packing-stations'],
    queryFn: fetchPackingStationLookups,
    enabled: packLookupsEnabled,
    meta: { suppressGlobalError: true },
  })
  const employeesQuery = useQuery({
    queryKey: ['lookups', 'employees'],
    queryFn: fetchEmployeeLookups,
    enabled: packLookupsEnabled,
    meta: { suppressGlobalError: true },
  })
  const detailQuery = useQuery({
    queryKey: ['packages', selectedId],
    queryFn: () => fetchPackage(selectedId!),
    enabled: !!selectedId,
  })

  const form = useForm<CreatePackageFormValues>({
    resolver: zodResolver(createPackageSchema),
    reValidateMode: 'onChange',
    defaultValues: {
      orderId: '',
      packageTypeId: '',
      packingStationId: '',
      packedByEmployeeId: '',
      weightKg: 1.5,
      items: [{ orderItemId: '', quantity: 1 }],
    },
  })

  const { fields, append, remove, replace } = useFieldArray({
    control: form.control,
    name: 'items',
  })

  const watchedOrderId = form.watch('orderId')
  const orderDetailQuery = useQuery({
    queryKey: ['orders', watchedOrderId],
    queryFn: () => fetchOrder(watchedOrderId),
    enabled:
      packLookupsEnabled &&
      canOrders &&
      !!watchedOrderId &&
      z.guid().safeParse(watchedOrderId).success,
    meta: { suppressGlobalError: true },
  })

  useEffect(() => {
    setPage(1)
  }, [debouncedSearch, statusFilter, sortBy, sortDir])

  useSyncedListSelection(packages, selectedId, setSelectedId)

  const orderDetailId = orderDetailQuery.data?.id
  const orderDetailItems = orderDetailQuery.data?.items
  useEffect(() => {
    if (!watchedOrderId || !z.guid().safeParse(watchedOrderId).success) {
      replace([{ orderItemId: '', quantity: 1 }])
      return
    }

    if (orderDetailId !== watchedOrderId) {
      replace([{ orderItemId: '', quantity: 1 }])
      return
    }

    const items = orderDetailItems ?? []
    replace(
      items.length
        ? items.map((item) => ({ orderItemId: item.id, quantity: item.quantity }))
        : [{ orderItemId: '', quantity: 1 }],
    )
  }, [watchedOrderId, orderDetailId, orderDetailItems, replace])

  const createMutation = useMutation({
    mutationFn: createPackage,
    meta: { suppressGlobalError: true },
    onSuccess: async (created) => {
      setBannerError(null)
      toast.success(`Spakowano ${created.packageNumber}`)
      await queryClient.invalidateQueries({ queryKey: ['packages'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'packages'] })
      setSelectedId(created.id)
      setCreateOpen(false)
      form.reset({
        orderId: '',
        packageTypeId: typesQuery.data?.[0]?.id ?? '',
        packingStationId: stationsQuery.data?.[0]?.id ?? '',
        packedByEmployeeId: employeesQuery.data?.[0]?.id ?? '',
        weightKg: 1.5,
        items: [{ orderItemId: '', quantity: 1 }],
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
        detail: error instanceof Error ? error.message : 'Nieznany błąd.',
      })
    },
  })

  const packageColumns = useMemo(() => {
    const helper = createColumnHelper<PackageListItem>()
    return [
      helper.accessor('packageNumber', {
        header: 'Paczka',
        cell: (info) => <span className="font-medium tabular-nums">{info.getValue()}</span>,
      }),
      helper.accessor('orderNumber', {
        header: 'Zamówienie',
        cell: (info) => (
          <span className="tabular-nums" onClick={(e) => e.stopPropagation()}>
            <EntityLink kind="orders" id={info.row.original.orderId}>
              {info.getValue()}
            </EntityLink>
          </span>
        ),
      }),
      helper.accessor('packingStationName', {
        header: 'Stanowisko',
        cell: (info) => (
          <span className="text-muted-foreground">{info.getValue()}</span>
        ),
      }),
      helper.accessor('status', {
        header: 'Status',
        cell: (info) => <StatusBadge status={info.getValue()} />,
      }),
      helper.accessor('packedAtUtc', {
        header: 'Spakowano',
        cell: (info) => {
          const value = info.getValue()
          return (
            <span className="text-muted-foreground">
              {value ? formatDateTime(value) : '-'}
            </span>
          )
        },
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
              <DropdownMenuItem asChild>
                <EntityLink
                  kind="orders"
                  id={row.original.orderId}
                  className="text-foreground hover:text-foreground w-full cursor-default font-normal no-underline"
                >
                  Otwórz zamówienie
                </EntityLink>
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        ),
      }),
    ]
  }, [])

  const detail = detailQuery.data
  const orderOptions = (ordersQuery.data?.items ?? [])
    .filter((o) => canPackOrder(o.status))
    .map((o) => ({
      value: o.id,
      label: `${o.orderNumber} - ${o.customerName}`,
    }))
  const typeOptions = (typesQuery.data ?? []).map((t) => ({
    value: t.id,
    label: `${t.name} (${t.code})`,
  }))
  const stationOptions = (stationsQuery.data ?? []).map((s) => ({
    value: s.id,
    label: `${s.name} (${s.code})`,
  }))
  const employeeOptions = (employeesQuery.data ?? []).map((e) => ({
    value: e.id,
    label: e.displayName,
  }))
  const orderItemOptions = (orderDetailQuery.data?.items ?? []).map((i) => ({
    value: i.id,
    label: `${i.productName} · ${i.productSku} (×${i.quantity})`,
  }))

  function openCreate() {
    form.setValue('packageTypeId', typesQuery.data?.[0]?.id ?? '')
    form.setValue('packingStationId', stationsQuery.data?.[0]?.id ?? '')
    form.setValue('packedByEmployeeId', employeesQuery.data?.[0]?.id ?? '')
    setCreateOpen(true)
  }

  return (
    <div className="grid gap-5">
      <PageHeader
        title="Paczki"
        description={
          canPack
            ? 'Spakuj zamówienie na stanowisku i wydrukuj etykietę.'
            : 'Rejestr paczek - podgląd bez pakowania.'
        }
        actions={
          canPack ? (
            <div className="flex flex-wrap gap-2">
              <Button type="button" size="sm" variant="outline" asChild>
                <Link to="/packing">Stanowisko pakowania</Link>
              </Button>
              <Button type="button" size="sm" onClick={openCreate}>
                <Plus className="size-4" />
                Spakuj paczkę
              </Button>
            </div>
          ) : undefined
        }
      />

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.2fr)_minmax(17rem,0.8fr)]">
        <Card className="overflow-hidden py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <ListToolbar
              query={search}
              onQueryChange={setSearch}
              placeholder="Numer paczki lub zamówienia…"
              chips={statusChips}
              activeChipId={statusFilter}
              onChipChange={setStatusFilter}
              countLabel={`${totalCount}`}
            />
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {packagesQuery.isLoading ? <TableListSkeleton columns={6} rows={7} /> : null}
            {packagesQuery.isError ? (
              <div className="p-4">
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać paczek</AlertTitle>
                  <AlertDescription>
                    {packagesQuery.error instanceof Error
                      ? packagesQuery.error.message
                      : 'Nieznany błąd.'}
                  </AlertDescription>
                </Alert>
              </div>
            ) : null}
            {!packagesQuery.isLoading && !packagesQuery.isError ? (
              <EntityDataTable
                columns={packageColumns}
                data={packages}
                sorting={sorting}
                onSortingChange={setSorting}
                selectedId={selectedId}
                getRowId={(row) => row.id}
                onRowClick={(row) => setSelectedId(row.id)}
                empty={
                  <div className="p-4">
                    <OperationalEmptyState
                      icon={<Package />}
                      title={
                        search || statusFilter !== 'all'
                          ? 'Brak wyników dla filtrów'
                          : 'Brak paczek'
                      }
                      description={
                        search || statusFilter !== 'all'
                          ? 'Zmień filtr albo wyczyść wyszukiwanie.'
                          : canPack
                            ? 'Spakuj pozycje z zamówienia.'
                            : 'Brak paczek w rejestrze.'
                      }
                      action={
                        canPack ? (
                          <Button type="button" size="sm" onClick={openCreate}>
                            Spakuj paczkę
                          </Button>
                        ) : undefined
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
            {!selectedId ? (
              <OperationalEmptyState
                icon={<Package />}
                title="Wybierz paczkę"
                description="Kliknij wiersz na liście."
              />
            ) : detailQuery.isLoading ? (
              <DetailPanelSkeleton />
            ) : detailQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Nie znaleziono paczki</AlertTitle>
                <AlertDescription>
                  {isApiProblemError(detailQuery.error)
                    ? (detailQuery.error.problem.detail ?? detailQuery.error.message)
                    : detailQuery.error instanceof Error
                      ? detailQuery.error.message
                      : 'Nieznany błąd.'}
                </AlertDescription>
              </Alert>
            ) : detail ? (
              <div className="grid gap-4 text-sm">
                <DocumentHeader
                  documentType="Paczka"
                  number={detail.packageNumber}
                  status={detail.status}
                  meta={
                    detail.packedAtUtc ? `Spakowano ${formatDateTime(detail.packedAtUtc)}` : undefined
                  }
                />
                <dl className="grid gap-3 sm:grid-cols-2">
                  <div>
                    <dt className="text-muted-foreground text-xs">Zamówienie</dt>
                    <dd className="tabular-nums">
                      <EntityLink kind="orders" id={detail.orderId}>
                        {detail.orderNumber}
                      </EntityLink>
                    </dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Typ</dt>
                    <dd>{detail.packageTypeName}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Stanowisko</dt>
                    <dd>{detail.packingStationName}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Pakował</dt>
                    <dd>{detail.packedByEmployeeName}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Waga</dt>
                    <dd className="tabular-nums">
                      {detail.weightKg != null ? `${detail.weightKg.toFixed(3)} kg` : '-'}
                    </dd>
                  </div>
                </dl>
                <PackageLabelActions packageId={detail.id} packageNumber={detail.packageNumber} />
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Produkt</TableHead>
                      <TableHead>Ilość</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {detail.items.map((item) => (
                      <TableRow key={item.id}>
                        <TableCell>
                          {item.productName}
                          <span className="text-muted-foreground"> · {item.productSku}</span>
                        </TableCell>
                        <TableCell className="tabular-nums">{item.quantity}</TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
                <DocumentActivityTimeline entityType="Package" entityId={detail.id} />
              </div>
            ) : null}
          </CardContent>
        </Card>
      </div>

      <Sheet open={createOpen} onOpenChange={setCreateOpen}>
        <SheetContent side="right" className="w-full gap-0 sm:max-w-lg">
          <SheetHeader>
            <SheetTitle>Spakuj paczkę</SheetTitle>
            <SheetDescription>Numer paczki nadamy automatycznie po zapisie.</SheetDescription>
          </SheetHeader>
          <form
            className="flex min-h-0 flex-1 flex-col"
            onSubmit={form.handleSubmit((values) => createMutation.mutate(values))}
          >
            <div className="grid flex-1 gap-4 overflow-y-auto px-4 pb-2">
              {bannerError ? (
                <Alert variant="destructive">
                  <AlertTitle>{bannerError.title}</AlertTitle>
                  <AlertDescription>{bannerError.detail}</AlertDescription>
                </Alert>
              ) : null}
              <div className="grid gap-2">
                <Label>Zamówienie</Label>
                <Controller
                  control={form.control}
                  name="orderId"
                  render={({ field }) => (
                    <LookupCombobox
                      value={field.value}
                      onChange={field.onChange}
                      onBlur={field.onBlur}
                      options={orderOptions}
                      placeholder="Wybierz zamówienie…"
                      invalid={!!form.formState.errors.orderId}
                    />
                  )}
                />
              </div>
              <div className="grid gap-3 sm:grid-cols-2">
                <div className="grid gap-2">
                  <Label>Typ paczki</Label>
                  <Controller
                    control={form.control}
                    name="packageTypeId"
                    render={({ field }) => (
                      <LookupCombobox
                        value={field.value}
                        onChange={field.onChange}
                        options={typeOptions}
                        placeholder="Typ…"
                        invalid={!!form.formState.errors.packageTypeId}
                      />
                    )}
                  />
                </div>
                <div className="grid gap-2">
                  <Label>Stanowisko</Label>
                  <Controller
                    control={form.control}
                    name="packingStationId"
                    render={({ field }) => (
                      <LookupCombobox
                        value={field.value}
                        onChange={field.onChange}
                        options={stationOptions}
                        placeholder="Stanowisko…"
                        invalid={!!form.formState.errors.packingStationId}
                      />
                    )}
                  />
                </div>
              </div>
              <div className="grid gap-3 sm:grid-cols-2">
                <div className="grid gap-2">
                  <Label>Pracownik</Label>
                  <Controller
                    control={form.control}
                    name="packedByEmployeeId"
                    render={({ field }) => (
                      <LookupCombobox
                        value={field.value}
                        onChange={field.onChange}
                        options={employeeOptions}
                        placeholder="Pracownik…"
                        invalid={!!form.formState.errors.packedByEmployeeId}
                      />
                    )}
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
              <div className="grid gap-3">
                <div className="flex items-center justify-between">
                  <Label>Pozycje</Label>
                  <Button
                    type="button"
                    size="sm"
                    variant="outline"
                    onClick={() => append({ orderItemId: '', quantity: 1 })}
                    disabled={!orderItemOptions.length}
                  >
                    <Plus className="size-4" />
                    Linia
                  </Button>
                </div>
                {fields.map((field, index) => (
                  <div key={field.id} className="grid gap-2 sm:grid-cols-[1fr_5rem_auto]">
                    <Controller
                      control={form.control}
                      name={`items.${index}.orderItemId`}
                      render={({ field: itemField }) => (
                        <LookupCombobox
                          value={itemField.value}
                          onChange={itemField.onChange}
                          options={orderItemOptions}
                          placeholder="Pozycja…"
                        />
                      )}
                    />
                    <Input
                      type="number"
                      {...form.register(`items.${index}.quantity`, { valueAsNumber: true })}
                    />
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon"
                      disabled={fields.length <= 1}
                      onClick={() => remove(index)}
                    >
                      <Trash2 className="size-4" />
                    </Button>
                  </div>
                ))}
              </div>
            </div>
            <SheetFooter className="border-border border-t">
              <Button type="submit" disabled={createMutation.isPending}>
                {createMutation.isPending ? 'Zapisywanie…' : 'Zapisz paczkę'}
              </Button>
            </SheetFooter>
          </form>
        </SheetContent>
      </Sheet>
    </div>
  )
}
