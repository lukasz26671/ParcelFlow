import { useEffect, useMemo, useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { createColumnHelper, type SortingState } from '@tanstack/react-table'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { Link } from '@tanstack/react-router'
import { FlaskConical, LayoutGrid, MoreHorizontal, Plus, Truck } from 'lucide-react'
import { toast } from 'sonner'
import { DocumentActivityTimeline } from '@/components/DocumentActivityTimeline'
import { DocumentHeader } from '@/components/DocumentHeader'
import { EntityDataTable, PaginationBar } from '@/components/data-table/EntityDataTable'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { EntityLink } from '@/components/EntityLink'
import { ListToolbar } from '@/components/ListToolbar'
import { LookupCombobox } from '@/components/LookupCombobox'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { useDebouncedValue } from '@/hooks/useDebouncedValue'
import { useFocusId } from '@/hooks/useFocusId'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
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
import { Textarea } from '@/components/ui/textarea'
import { fetchEmployeeLookups } from '@/features/packages/api'
import {
  createShipment,
  fetchCarrierLookups,
  fetchPackageLookups,
  fetchShipment,
  fetchShipments,
  fetchSortingZoneLookups,
} from '@/features/shipments/api'
import type { ShipmentListItem } from '@/features/shipments/types'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { formatDateTime } from '@/lib/format'
import { statusLabel } from '@/lib/status'
import { canShipPackage } from '@/lib/workflow'

const createShipmentSchema = z.object({
  packageId: z.guid({ error: 'Wybierz paczkę.' }),
  carrierId: z.guid({ error: 'Wybierz przewoźnika.' }),
  sortingZoneId: z.union([z.guid(), z.literal('')]).optional(),
  employeeId: z.union([z.guid(), z.literal('')]).optional(),
  eventNotes: z.string().max(512).optional(),
})

type CreateShipmentFormValues = z.infer<typeof createShipmentSchema>

const statusChips = [
  { id: 'all', label: 'Wszystkie' },
  { id: 'Created', label: statusLabel('Created') },
  { id: 'HandedOver', label: statusLabel('HandedOver') },
  { id: 'InTransit', label: statusLabel('InTransit') },
  { id: 'Delivered', label: statusLabel('Delivered') },
  { id: 'Returned', label: statusLabel('Returned') },
]

export function ShipmentsPage() {
  const queryClient = useQueryClient()
  const { openDiagnostics } = useErrorPresenter()
  const { hasPermission } = useSession()
  const canSimulate = hasPermission(Permissions.ShipmentsSimulate)
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [createOpen, setCreateOpen] = useState(false)
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, 300)
  const [statusFilter, setStatusFilter] = useState('all')
  const [page, setPage] = useState(1)
  const [sorting, setSorting] = useState<SortingState>([{ id: 'trackingNumber', desc: true }])
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)
  useFocusId(setSelectedId)

  const sortBy = sorting[0]?.id ?? 'trackingNumber'
  const sortDir = sorting[0]?.desc ? 'desc' : 'asc'
  const listQuery = {
    search: debouncedSearch.trim() || undefined,
    status: statusFilter === 'all' ? undefined : statusFilter,
    page,
    pageSize: 20,
    sortBy,
    sortDir: sortDir as 'asc' | 'desc',
  }

  const shipmentsQuery = useQuery({
    queryKey: ['shipments', listQuery],
    queryFn: () => fetchShipments(listQuery),
  })
  const shipments = shipmentsQuery.data?.items ?? []
  const totalCount = shipmentsQuery.data?.totalCount ?? 0

  const packagesQuery = useQuery({
    queryKey: ['lookups', 'packages'],
    queryFn: fetchPackageLookups,
  })
  const carriersQuery = useQuery({
    queryKey: ['lookups', 'carriers'],
    queryFn: fetchCarrierLookups,
  })
  const zonesQuery = useQuery({
    queryKey: ['lookups', 'sorting-zones'],
    queryFn: fetchSortingZoneLookups,
  })
  const employeesQuery = useQuery({
    queryKey: ['lookups', 'employees'],
    queryFn: fetchEmployeeLookups,
  })
  const detailQuery = useQuery({
    queryKey: ['shipments', selectedId],
    queryFn: () => fetchShipment(selectedId!),
    enabled: !!selectedId,
  })

  const form = useForm<CreateShipmentFormValues>({
    resolver: zodResolver(createShipmentSchema),
    reValidateMode: 'onChange',
    defaultValues: {
      packageId: '',
      carrierId: '',
      sortingZoneId: '',
      employeeId: '',
      eventNotes: '',
    },
  })

  useEffect(() => {
    setPage(1)
  }, [debouncedSearch, statusFilter, sortBy, sortDir])

  useEffect(() => {
    if (!shipments.length || selectedId) return
    setSelectedId(shipments[0]!.id)
  }, [shipments, selectedId])

  const createMutation = useMutation({
    mutationFn: createShipment,
    onSuccess: async (created) => {
      setBannerError(null)
      toast.success(`Utworzono wysyłkę ${created.trackingNumber}`)
      await queryClient.invalidateQueries({ queryKey: ['shipments'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'packages'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'shipments'] })
      setSelectedId(created.id)
      setCreateOpen(false)
      form.reset({
        packageId: '',
        carrierId: carriersQuery.data?.[0]?.id ?? '',
        sortingZoneId: zonesQuery.data?.[0]?.id ?? '',
        employeeId: employeesQuery.data?.[0]?.id ?? '',
        eventNotes: '',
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

  const shipmentColumns = useMemo(() => {
    const helper = createColumnHelper<ShipmentListItem>()
    return [
      helper.accessor('trackingNumber', {
        header: 'Nr przesyłki',
        cell: (info) => <span className="font-medium tabular-nums">{info.getValue()}</span>,
      }),
      helper.accessor('packageNumber', {
        header: 'Paczka',
        cell: (info) => (
          <span className="tabular-nums" onClick={(e) => e.stopPropagation()}>
            <EntityLink kind="packages" id={info.row.original.packageId}>
              {info.getValue()}
            </EntityLink>
          </span>
        ),
      }),
      helper.accessor('carrierName', {
        header: 'Przewoźnik',
        cell: (info) => <span className="text-muted-foreground">{info.getValue()}</span>,
      }),
      helper.accessor('status', {
        header: 'Status',
        cell: (info) => <StatusBadge status={info.getValue()} />,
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
                  kind="packages"
                  id={row.original.packageId}
                  className="text-foreground hover:text-foreground w-full cursor-default font-normal no-underline"
                >
                  Otwórz paczkę
                </EntityLink>
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        ),
      }),
    ]
  }, [])

  const detail = detailQuery.data
  const packageOptions = (packagesQuery.data ?? [])
    .filter((p) => canShipPackage(p.status, p.hasActiveShipment))
    .map((p) => ({
      value: p.id,
      label: `${p.packageNumber} — ${p.orderNumber}`,
    }))
  const carrierOptions = (carriersQuery.data ?? []).map((c) => ({
    value: c.id,
    label: c.name,
  }))
  const zoneOptions = (zonesQuery.data ?? []).map((z) => ({
    value: z.id,
    label: z.name,
  }))
  const employeeOptions = (employeesQuery.data ?? []).map((e) => ({
    value: e.id,
    label: e.displayName,
  }))

  function openCreate() {
    const shipable = packagesQuery.data?.find((p) =>
      canShipPackage(p.status, p.hasActiveShipment),
    )
    form.setValue('packageId', shipable?.id ?? '')
    form.setValue('carrierId', carriersQuery.data?.[0]?.id ?? '')
    form.setValue('sortingZoneId', zonesQuery.data?.[0]?.id ?? '')
    form.setValue('employeeId', employeesQuery.data?.[0]?.id ?? '')
    setCreateOpen(true)
  }

  return (
    <div className="grid gap-5">
      <PageHeader
        title="Wysyłki"
        description="Przekaż paczkę przewoźnikowi — tracking nadamy automatycznie."
        actions={
          <div className="flex flex-wrap items-center gap-2">
            <Button asChild variant="outline" size="sm" className="gap-2">
              <Link to="/work/shipping">
                <LayoutGrid className="size-4" />
                Tryb tablet
              </Link>
            </Button>
            {canSimulate ? (
              <Button asChild variant="outline" size="sm" className="gap-2">
                <Link to="/work/shipping-simulator">
                  <FlaskConical className="size-4" />
                  Symulator
                </Link>
              </Button>
            ) : null}
            <Button type="button" size="sm" onClick={openCreate}>
              <Plus className="size-4" />
              Nowa wysyłka
            </Button>
          </div>
        }
      />

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.2fr)_minmax(17rem,0.8fr)]">
        <Card className="overflow-hidden py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <ListToolbar
              query={search}
              onQueryChange={setSearch}
              placeholder="Nr przesyłki, paczka, przewoźnik…"
              chips={statusChips}
              activeChipId={statusFilter}
              onChipChange={setStatusFilter}
              countLabel={`${totalCount}`}
            />
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {shipmentsQuery.isLoading ? <TableListSkeleton columns={5} rows={7} /> : null}
            {shipmentsQuery.isError ? (
              <div className="p-4">
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać wysyłek</AlertTitle>
                  <AlertDescription>
                    {shipmentsQuery.error instanceof Error
                      ? shipmentsQuery.error.message
                      : 'Nieznany błąd.'}
                  </AlertDescription>
                </Alert>
              </div>
            ) : null}
            {!shipmentsQuery.isLoading && !shipmentsQuery.isError ? (
              <EntityDataTable
                columns={shipmentColumns}
                data={shipments}
                sorting={sorting}
                onSortingChange={setSorting}
                selectedId={selectedId}
                getRowId={(row) => row.id}
                onRowClick={(row) => setSelectedId(row.id)}
                empty={
                  <div className="p-4">
                    <OperationalEmptyState
                      icon={<Truck />}
                      title={
                        search || statusFilter !== 'all'
                          ? 'Brak wyników dla filtrów'
                          : 'Brak wysyłek'
                      }
                      description={
                        search || statusFilter !== 'all'
                          ? 'Zmień filtr albo wyczyść wyszukiwanie.'
                          : 'Najpierw spakuj paczkę bez aktywnej wysyłki.'
                      }
                      action={
                        <Button type="button" size="sm" onClick={openCreate}>
                          Nowa wysyłka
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
            {!selectedId ? (
              <OperationalEmptyState
                icon={<Truck />}
                title="Wybierz wysyłkę"
                description="Kliknij wiersz na liście."
              />
            ) : detailQuery.isLoading ? (
              <DetailPanelSkeleton />
            ) : detailQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Nie znaleziono wysyłki</AlertTitle>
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
                  documentType="Wysyłka"
                  number={detail.trackingNumber}
                  status={detail.status}
                  meta="Nr przesyłki wewnętrzny (nie kurierski)"
                />
                <dl className="grid gap-3 sm:grid-cols-2">
                  <div>
                    <dt className="text-muted-foreground text-xs">Paczka</dt>
                    <dd className="tabular-nums">
                      <EntityLink kind="packages" id={detail.packageId}>
                        {detail.packageNumber}
                      </EntityLink>
                    </dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Przewoźnik</dt>
                    <dd>{detail.carrierName}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Strefa</dt>
                    <dd>{detail.sortingZoneName ?? '—'}</dd>
                  </div>
                </dl>
                <div>
                  <p className="text-muted-foreground mb-2 text-xs">Zdarzenia wysyłki</p>
                  <ul className="grid gap-2">
                    {detail.events.map((ev) => (
                      <li key={ev.id} className="border-border rounded-sm border px-3 py-2">
                        <div className="flex items-center justify-between gap-2">
                          <span className="font-medium">{statusLabel(ev.eventType)}</span>
                          <span className="text-muted-foreground text-xs">
                            {formatDateTime(ev.occurredAtUtc)}
                          </span>
                        </div>
                        {ev.notes ? <p className="mt-1">{ev.notes}</p> : null}
                        {ev.employeeName ? (
                          <p className="text-muted-foreground text-xs">{ev.employeeName}</p>
                        ) : null}
                      </li>
                    ))}
                  </ul>
                </div>
                <DocumentActivityTimeline entityType="Shipment" entityId={detail.id} />
              </div>
            ) : null}
          </CardContent>
        </Card>
      </div>

      <Sheet open={createOpen} onOpenChange={setCreateOpen}>
        <SheetContent side="right" className="w-full gap-0 sm:max-w-lg">
          <SheetHeader>
            <SheetTitle>Nowa wysyłka</SheetTitle>
            <SheetDescription>
              Numer tracking nadamy automatycznie. Wybierz paczkę i przewoźnika.
            </SheetDescription>
          </SheetHeader>
          <form
            className="flex min-h-0 flex-1 flex-col"
            onSubmit={form.handleSubmit((values) =>
              createMutation.mutate({
                packageId: values.packageId,
                carrierId: values.carrierId,
                sortingZoneId: values.sortingZoneId || null,
                employeeId: values.employeeId || null,
                eventNotes: values.eventNotes || null,
              }),
            )}
          >
            <div className="grid flex-1 gap-4 overflow-y-auto px-4 pb-2">
              {bannerError ? (
                <Alert variant="destructive">
                  <AlertTitle>{bannerError.title}</AlertTitle>
                  <AlertDescription>{bannerError.detail}</AlertDescription>
                </Alert>
              ) : null}
              <div className="grid gap-2">
                <Label>Paczka</Label>
                <Controller
                  control={form.control}
                  name="packageId"
                  render={({ field }) => (
                    <LookupCombobox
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
                  <Label>Przewoźnik</Label>
                  <Controller
                    control={form.control}
                    name="carrierId"
                    render={({ field }) => (
                      <LookupCombobox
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
                  <Label>Strefa sortowania</Label>
                  <Controller
                    control={form.control}
                    name="sortingZoneId"
                    render={({ field }) => (
                      <LookupCombobox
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
                <Label>Pracownik</Label>
                <Controller
                  control={form.control}
                  name="employeeId"
                  render={({ field }) => (
                    <LookupCombobox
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
              <Button type="submit" disabled={createMutation.isPending || !packageOptions.length}>
                {createMutation.isPending ? 'Zapisywanie…' : 'Zapisz wysyłkę'}
              </Button>
            </SheetFooter>
          </form>
        </SheetContent>
      </Sheet>
    </div>
  )
}