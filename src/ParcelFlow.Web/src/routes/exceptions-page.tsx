import { useEffect, useMemo, useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { createColumnHelper, type SortingState } from '@tanstack/react-table'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { AlertTriangle, CheckCircle2, MoreHorizontal, Plus } from 'lucide-react'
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
import { useDebouncedValue } from '@/hooks/useDebouncedValue'
import { useFocusId } from '@/hooks/useFocusId'
import { useSyncedListSelection } from '@/hooks/useSyncedListSelection'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from '@/components/ui/alert-dialog'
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
import { fetchPackageLookups } from '@/features/shipments/api'
import {
  createExceptionCase,
  fetchExceptionCase,
  fetchExceptionCases,
  fetchExceptionReasonLookups,
  fetchShipmentLookups,
  resolveExceptionCase,
} from '@/features/exceptions/api'
import type { ExceptionCaseListItem } from '@/features/exceptions/types'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { formatDateTime } from '@/lib/format'

const createExceptionSchema = z
  .object({
    packageId: z.union([z.guid(), z.literal('')]).optional(),
    shipmentId: z.union([z.guid(), z.literal('')]).optional(),
    assignedEmployeeId: z.union([z.guid(), z.literal('')]).optional(),
    exceptionReasonCodeId: z.guid('Wybierz powód z katalogu.'),
    notes: z.string().trim().max(1024).optional().or(z.literal('')),
  })
  .refine((v) => !!(v.packageId || v.shipmentId), {
    message: 'Powiąż paczkę lub wysyłkę.',
    path: ['packageId'],
  })

type CreateExceptionFormValues = z.infer<typeof createExceptionSchema>

const statusChips = [
  { id: 'all', label: 'Wszystkie' },
  { id: 'Open', label: 'Otwarte' },
  { id: 'InProgress', label: 'W toku' },
  { id: 'Resolved', label: 'Zamknięte' },
]

export function ExceptionsPage() {
  const queryClient = useQueryClient()
  const { openDiagnostics } = useErrorPresenter()
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [createOpen, setCreateOpen] = useState(false)
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, 300)
  const [statusFilter, setStatusFilter] = useState('all')
  const [page, setPage] = useState(1)
  const [sorting, setSorting] = useState<SortingState>([{ id: 'openedAtUtc', desc: true }])
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)
  useFocusId(setSelectedId)

  const sortBy = sorting[0]?.id ?? 'openedAtUtc'
  const sortDir = sorting[0]?.desc ? 'desc' : 'asc'
  const listQuery = {
    search: debouncedSearch.trim() || undefined,
    status: statusFilter === 'all' ? undefined : statusFilter,
    page,
    pageSize: 20,
    sortBy,
    sortDir: sortDir as 'asc' | 'desc',
  }

  const casesQuery = useQuery({
    queryKey: ['exceptions', listQuery],
    queryFn: () => fetchExceptionCases(listQuery),
  })
  const cases = casesQuery.data?.items ?? []
  const totalCount = casesQuery.data?.totalCount ?? 0

  const packagesQuery = useQuery({
    queryKey: ['lookups', 'packages'],
    queryFn: fetchPackageLookups,
  })
  const shipmentsQuery = useQuery({
    queryKey: ['lookups', 'shipments'],
    queryFn: fetchShipmentLookups,
  })
  const employeesQuery = useQuery({
    queryKey: ['lookups', 'employees'],
    queryFn: fetchEmployeeLookups,
  })
  const reasonsQuery = useQuery({
    queryKey: ['lookups', 'exception-reasons'],
    queryFn: fetchExceptionReasonLookups,
  })
  const detailQuery = useQuery({
    queryKey: ['exceptions', selectedId],
    queryFn: () => fetchExceptionCase(selectedId!),
    enabled: !!selectedId,
  })

  const form = useForm<CreateExceptionFormValues>({
    resolver: zodResolver(createExceptionSchema),
    reValidateMode: 'onChange',
    defaultValues: {
      packageId: '',
      shipmentId: '',
      assignedEmployeeId: '',
      exceptionReasonCodeId: '',
      notes: '',
    },
  })

  useEffect(() => {
    setPage(1)
  }, [debouncedSearch, statusFilter, sortBy, sortDir])

  useSyncedListSelection(cases, selectedId, setSelectedId)

  const createMutation = useMutation({
    mutationFn: createExceptionCase,
    meta: { suppressGlobalError: true },
    onSuccess: async (created) => {
      setBannerError(null)
      toast.success(`Otwarto ${created.caseNumber}`)
      await queryClient.invalidateQueries({ queryKey: ['exceptions'] })
      await queryClient.invalidateQueries({ queryKey: ['audit'] })
      setSelectedId(created.id)
      setCreateOpen(false)
      form.reset({
        packageId: '',
        shipmentId: '',
        assignedEmployeeId: employeesQuery.data?.[0]?.id ?? '',
        exceptionReasonCodeId: reasonsQuery.data?.[0]?.id ?? '',
        notes: '',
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

  const resolveMutation = useMutation({
    mutationFn: resolveExceptionCase,
    meta: { suppressGlobalError: true },
    onSuccess: async (resolved) => {
      toast.success(`Zamknięto ${resolved.caseNumber}`)
      await queryClient.invalidateQueries({ queryKey: ['exceptions'] })
      await queryClient.invalidateQueries({ queryKey: ['exceptions', resolved.id] })
      await queryClient.invalidateQueries({ queryKey: ['audit'] })
    },
    onError: (error) => {
      if (isApiProblemError(error)) {
        toast.error(error.problem.detail ?? error.message)
        if (error.status >= 500) openDiagnostics(error.problem)
        return
      }
      toast.error(error instanceof Error ? error.message : 'Nieznany błąd.')
    },
  })

  const exceptionColumns = useMemo(() => {
    const helper = createColumnHelper<ExceptionCaseListItem>()
    return [
      helper.accessor('caseNumber', {
        header: 'Incydent',
        cell: (info) => <span className="font-medium tabular-nums">{info.getValue()}</span>,
      }),
      helper.accessor('reason', {
        header: 'Powód',
        enableSorting: false,
        cell: (info) => (
          <span className="text-muted-foreground max-w-[20rem] truncate">{info.getValue()}</span>
        ),
      }),
      helper.accessor('status', {
        header: 'Status',
        cell: (info) => <StatusBadge status={info.getValue()} />,
      }),
      helper.accessor('openedAtUtc', {
        header: 'Otwarto',
        cell: (info) => (
          <span className="text-muted-foreground">{formatDateTime(info.getValue())}</span>
        ),
      }),
      helper.display({
        id: 'actions',
        header: '',
        enableSorting: false,
        cell: ({ row }) => {
          const hasPackage = row.original.packageId && row.original.packageNumber
          const hasShipment = row.original.shipmentId && row.original.trackingNumber
          return (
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
                {hasPackage ? (
                  <DropdownMenuItem asChild>
                    <EntityLink
                      kind="packages"
                      id={row.original.packageId!}
                      className="text-foreground hover:text-foreground w-full cursor-default font-normal no-underline"
                    >
                      Otwórz paczkę
                    </EntityLink>
                  </DropdownMenuItem>
                ) : null}
                {hasShipment ? (
                  <DropdownMenuItem asChild>
                    <EntityLink
                      kind="shipments"
                      id={row.original.shipmentId!}
                      className="text-foreground hover:text-foreground w-full cursor-default font-normal no-underline"
                    >
                      Otwórz wysyłkę
                    </EntityLink>
                  </DropdownMenuItem>
                ) : null}
              </DropdownMenuContent>
            </DropdownMenu>
          )
        },
      }),
    ]
  }, [])

  const detail = detailQuery.data
  const packageOptions = (packagesQuery.data ?? []).map((p) => ({
    value: p.id,
    label: `${p.packageNumber} - ${p.orderNumber}`,
  }))
  const shipmentOptions = (shipmentsQuery.data ?? []).map((s) => ({
    value: s.id,
    label: `${s.trackingNumber} - ${s.packageNumber}`,
  }))
  const employeeOptions = (employeesQuery.data ?? []).map((e) => ({
    value: e.id,
    label: e.displayName,
  }))
  const reasonOptions = (reasonsQuery.data ?? []).map((r) => ({
    value: r.id,
    label: `${r.code} - ${r.name}`,
  }))

  const canResolve = detail && detail.status !== 'Resolved' && detail.status !== 'Cancelled'

  function openCreate() {
    form.reset({
      packageId: packagesQuery.data?.[0]?.id ?? '',
      shipmentId: '',
      assignedEmployeeId: employeesQuery.data?.[0]?.id ?? '',
      exceptionReasonCodeId: reasonsQuery.data?.[0]?.id ?? '',
      notes: '',
    })
    setCreateOpen(true)
  }

  return (
    <div className="grid gap-5">
      <PageHeader
        title="Incydenty"
        description="Zgłoś problem na paczce lub wysyłce, przypisz operatora, zamknij po naprawie."
        actions={
          <Button type="button" size="sm" onClick={openCreate}>
            <Plus className="size-4" />
            Nowy incydent
          </Button>
        }
      />

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.2fr)_minmax(17rem,0.8fr)]">
        <Card className="overflow-hidden py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <ListToolbar
              query={search}
              onQueryChange={setSearch}
              placeholder="Numer, powód, paczka…"
              chips={statusChips}
              activeChipId={statusFilter}
              onChipChange={setStatusFilter}
              countLabel={`${totalCount}`}
            />
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {casesQuery.isLoading ? <TableListSkeleton columns={5} rows={7} /> : null}
            {casesQuery.isError ? (
              <div className="p-4">
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać incydentów</AlertTitle>
                  <AlertDescription>
                    {casesQuery.error instanceof Error
                      ? casesQuery.error.message
                      : 'Nieznany błąd.'}
                  </AlertDescription>
                </Alert>
              </div>
            ) : null}
            {!casesQuery.isLoading && !casesQuery.isError ? (
              <EntityDataTable
                columns={exceptionColumns}
                data={cases}
                sorting={sorting}
                onSortingChange={setSorting}
                selectedId={selectedId}
                getRowId={(row) => row.id}
                onRowClick={(row) => setSelectedId(row.id)}
                empty={
                  <div className="p-4">
                    <OperationalEmptyState
                      icon={<AlertTriangle />}
                      title={
                        search || statusFilter !== 'all'
                          ? 'Brak wyników dla filtrów'
                          : 'Brak incydentów'
                      }
                      description={
                        search || statusFilter !== 'all'
                          ? 'Zmień filtr albo wyczyść wyszukiwanie.'
                          : 'Zgłoś uszkodzenie, brak towaru lub problem z wysyłką.'
                      }
                      action={
                        <Button type="button" size="sm" onClick={openCreate}>
                          Nowy incydent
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
                icon={<AlertTriangle />}
                title="Wybierz incydent"
                description="Kliknij wiersz na liście."
              />
            ) : detailQuery.isLoading ? (
              <DetailPanelSkeleton />
            ) : detailQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Nie znaleziono incydentu</AlertTitle>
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
                  documentType="Incydent"
                  number={detail.caseNumber}
                  status={detail.status}
                  meta={`Otwarto ${formatDateTime(detail.openedAtUtc)}`}
                  primaryAction={
                    canResolve ? (
                      <AlertDialog>
                        <AlertDialogTrigger asChild>
                          <Button
                            type="button"
                            variant="secondary"
                            size="sm"
                            disabled={resolveMutation.isPending}
                          >
                            <CheckCircle2 className="size-4" />
                            {resolveMutation.isPending ? 'Zamykanie…' : 'Zamknij'}
                          </Button>
                        </AlertDialogTrigger>
                        <AlertDialogContent>
                          <AlertDialogHeader>
                            <AlertDialogTitle>Zamknąć {detail.caseNumber}?</AlertDialogTitle>
                            <AlertDialogDescription>
                              Potwierdź, że problem został rozwiązany. Status zmieni się na
                              Zamknięty - bez odliczania SLA (brak reguł SLA w modelu).
                            </AlertDialogDescription>
                          </AlertDialogHeader>
                          <AlertDialogFooter>
                            <AlertDialogCancel>Anuluj</AlertDialogCancel>
                            <AlertDialogAction
                              onClick={() => resolveMutation.mutate(detail.id)}
                            >
                              Zamknij incydent
                            </AlertDialogAction>
                          </AlertDialogFooter>
                        </AlertDialogContent>
                      </AlertDialog>
                    ) : undefined
                  }
                />
                <div>
                  <p className="text-muted-foreground text-xs">Powód</p>
                  <p>
                    <span className="tabular-nums">{detail.reasonCode}</span>
                    {' - '}
                    {detail.reason}
                  </p>
                  {detail.notes ? (
                    <p className="text-muted-foreground mt-1 text-sm">{detail.notes}</p>
                  ) : null}
                </div>
                <dl className="grid gap-3 sm:grid-cols-2">
                  <div>
                    <dt className="text-muted-foreground text-xs">Paczka</dt>
                    <dd className="tabular-nums">
                      {detail.packageId && detail.packageNumber ? (
                        <EntityLink kind="packages" id={detail.packageId}>
                          {detail.packageNumber}
                        </EntityLink>
                      ) : (
                        '-'
                      )}
                    </dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Nr przesyłki</dt>
                    <dd className="tabular-nums">
                      {detail.shipmentId && detail.trackingNumber ? (
                        <EntityLink kind="shipments" id={detail.shipmentId}>
                          {detail.trackingNumber}
                        </EntityLink>
                      ) : (
                        '-'
                      )}
                    </dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Przypisany</dt>
                    <dd>{detail.assignedEmployeeName ?? '-'}</dd>
                  </div>
                  {detail.resolvedAtUtc ? (
                    <div>
                      <dt className="text-muted-foreground text-xs">Zamknięto</dt>
                      <dd>{formatDateTime(detail.resolvedAtUtc)}</dd>
                    </div>
                  ) : null}
                </dl>
                <DocumentActivityTimeline entityType="ExceptionCase" entityId={detail.id} />
              </div>
            ) : null}
          </CardContent>
        </Card>
      </div>

      <Sheet open={createOpen} onOpenChange={setCreateOpen}>
        <SheetContent side="right" className="w-full gap-0 sm:max-w-lg">
          <SheetHeader>
            <SheetTitle>Nowy incydent</SheetTitle>
            <SheetDescription>Numer nadamy automatycznie po zapisie.</SheetDescription>
          </SheetHeader>
          <form
            className="flex min-h-0 flex-1 flex-col"
            onSubmit={form.handleSubmit((values) =>
              createMutation.mutate({
                packageId: values.packageId || null,
                shipmentId: values.shipmentId || null,
                assignedEmployeeId: values.assignedEmployeeId || null,
                exceptionReasonCodeId: values.exceptionReasonCodeId,
                notes: values.notes || null,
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
              <div className="grid gap-3 sm:grid-cols-2">
                <div className="grid gap-2">
                  <Label>Paczka</Label>
                  <Controller
                    control={form.control}
                    name="packageId"
                    render={({ field }) => (
                      <LookupCombobox
                        value={field.value ?? ''}
                        onChange={field.onChange}
                        options={packageOptions}
                        placeholder="Opcjonalnie…"
                        invalid={!!form.formState.errors.packageId}
                      />
                    )}
                  />
                  {form.formState.errors.packageId ? (
                    <p className="text-destructive text-xs">
                      {form.formState.errors.packageId.message}
                    </p>
                  ) : null}
                </div>
                <div className="grid gap-2">
                  <Label>Wysyłka</Label>
                  <Controller
                    control={form.control}
                    name="shipmentId"
                    render={({ field }) => (
                      <LookupCombobox
                        value={field.value ?? ''}
                        onChange={field.onChange}
                        options={shipmentOptions}
                        placeholder="Opcjonalnie…"
                      />
                    )}
                  />
                </div>
              </div>
              <div className="grid gap-2">
                <Label>Przypisanie</Label>
                <Controller
                  control={form.control}
                  name="assignedEmployeeId"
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
                <Label>Powód</Label>
                <Controller
                  control={form.control}
                  name="exceptionReasonCodeId"
                  render={({ field }) => (
                    <LookupCombobox
                      value={field.value ?? ''}
                      onChange={field.onChange}
                      options={reasonOptions}
                      placeholder="Wybierz powód…"
                      invalid={!!form.formState.errors.exceptionReasonCodeId}
                    />
                  )}
                />
                {form.formState.errors.exceptionReasonCodeId ? (
                  <p className="text-destructive text-xs">
                    {form.formState.errors.exceptionReasonCodeId.message}
                  </p>
                ) : null}
              </div>
              <div className="grid gap-2">
                <Label htmlFor="notes">Notatki</Label>
                <Textarea id="notes" rows={3} {...form.register('notes')} />
                {form.formState.errors.notes ? (
                  <p className="text-destructive text-xs">{form.formState.errors.notes.message}</p>
                ) : null}
              </div>
            </div>
            <SheetFooter className="border-border border-t">
              <Button type="submit" disabled={createMutation.isPending}>
                {createMutation.isPending ? 'Zapisywanie…' : 'Otwórz incydent'}
              </Button>
            </SheetFooter>
          </form>
        </SheetContent>
      </Sheet>
    </div>
  )
}