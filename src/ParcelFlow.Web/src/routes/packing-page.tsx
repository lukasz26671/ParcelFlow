import { useEffect, useMemo, useRef, useState } from 'react'
import { Link } from '@tanstack/react-router'
import { Controller, useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { LayoutGrid, PackageCheck, ScanLine } from 'lucide-react'
import { toast } from 'sonner'
import { DocumentHeader } from '@/components/DocumentHeader'
import { PackageLabelActions } from '@/components/PackageLabelActions'
import { PageHeader } from '@/components/PageHeader'
import { StatusBadge } from '@/components/StatusBadge'
import { LookupCombobox } from '@/components/LookupCombobox'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { InputGroup, InputGroupAddon, InputGroupInput } from '@/components/ui/input-group'
import { Label } from '@/components/ui/label'
import { DetailPanelSkeleton, QueueListSkeleton } from '@/components/skeletons'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { fetchOrder, fetchOrders } from '@/features/orders/api'
import {
  createPackage,
  fetchEmployeeLookups,
  fetchPackageTypeLookups,
  fetchPackingStationLookups,
} from '@/features/packages/api'
import { useSession } from '@/features/session/SessionProvider'
import { getErrorMessage, isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { formatDateTime, formatMoney } from '@/lib/format'
import { cn } from '@/lib/utils'
import { canPackOrder, packOrderBlockedReason } from '@/lib/workflow'

const packingSchema = z.object({
  packageTypeId: z.guid({ error: 'Wybierz typ paczki.' }),
  packingStationId: z.guid({ error: 'Wybierz stanowisko.' }),
  packedByEmployeeId: z.guid({ error: 'Wybierz pracownika.' }),
  weightKg: z
    .number({ error: 'Waga musi być liczbą.' })
    .gt(0, 'Waga musi być większa od zera.')
    .max(1_000),
})

type PackingFormValues = z.infer<typeof packingSchema>

type PackingPageProps = {
  /** Tablet / workstation layout without office PageHeader. */
  mode?: 'office' | 'workstation'
}

export function PackingPage({ mode = 'office' }: PackingPageProps) {
  const workstation = mode === 'workstation'
  const queryClient = useQueryClient()
  const { openDiagnostics } = useErrorPresenter()
  const scanRef = useRef<HTMLInputElement>(null)
  const [scanValue, setScanValue] = useState('')
  const [selectedOrderId, setSelectedOrderId] = useState<string | null>(null)
  const [lastPackage, setLastPackage] = useState<{ id: string; number: string } | null>(null)
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)
  const [qtyOverrides, setQtyOverrides] = useState<Record<string, number>>({})

  const queueQuery = useQuery({
    queryKey: ['orders', 'packing-queue'],
    queryFn: () =>
      fetchOrders({
        status: 'Received',
        page: 1,
        pageSize: 50,
        sortBy: 'orderedAtUtc',
        sortDir: 'asc',
      }),
    refetchInterval: 30_000,
  })
  const packingQuery = useQuery({
    queryKey: ['orders', 'packing-in-progress'],
    queryFn: () =>
      fetchOrders({
        status: 'Packing',
        page: 1,
        pageSize: 50,
        sortBy: 'orderedAtUtc',
        sortDir: 'asc',
      }),
    refetchInterval: 30_000,
  })

  const queue = useMemo(() => {
    const received = queueQuery.data?.items ?? []
    const packing = packingQuery.data?.items ?? []
    const map = new Map(received.map((o) => [o.id, o]))
    for (const order of packing) map.set(order.id, order)
    return [...map.values()]
  }, [queueQuery.data?.items, packingQuery.data?.items])

  const detailQuery = useQuery({
    queryKey: ['orders', selectedOrderId],
    queryFn: () => fetchOrder(selectedOrderId!),
    enabled: !!selectedOrderId,
  })

  const typesQuery = useQuery({
    queryKey: ['lookups', 'package-types'],
    queryFn: fetchPackageTypeLookups,
  })
  const stationsQuery = useQuery({
    queryKey: ['lookups', 'packing-stations'],
    queryFn: fetchPackingStationLookups,
  })
  const employeesQuery = useQuery({
    queryKey: ['lookups', 'employees'],
    queryFn: fetchEmployeeLookups,
  })

  const { session } = useSession()

  const form = useForm<PackingFormValues>({
    resolver: zodResolver(packingSchema),
    reValidateMode: 'onChange',
    defaultValues: {
      packageTypeId: '',
      packingStationId: '',
      packedByEmployeeId: '',
      weightKg: 1.5,
    },
  })

  useEffect(() => {
    if (session?.employeeId) {
      form.setValue('packedByEmployeeId', session.employeeId)
    }
  }, [session?.employeeId, form])

  useEffect(() => {
    if (typesQuery.data?.[0]?.id && !form.getValues('packageTypeId')) {
      form.setValue('packageTypeId', typesQuery.data[0].id)
    }
    if (stationsQuery.data?.[0]?.id && !form.getValues('packingStationId')) {
      form.setValue('packingStationId', stationsQuery.data[0].id)
    }
  }, [typesQuery.data, stationsQuery.data, form])

  useEffect(() => {
    scanRef.current?.focus()
  }, [selectedOrderId, lastPackage])

  useEffect(() => {
    if (!queue.length) return
    if (!selectedOrderId || !queue.some((o) => o.id === selectedOrderId)) {
      setSelectedOrderId(queue[0]!.id)
    }
  }, [queue, selectedOrderId])

  // Zmiana zamówienia czyści ręczne korekty ilości (pozycje mają wartość domyślną z zamówienia).
  const detailId = detailQuery.data?.id
  const [qtyDetailId, setQtyDetailId] = useState(detailId)
  if (qtyDetailId !== detailId) {
    setQtyDetailId(detailId)
    setQtyOverrides({})
  }

  const createMutation = useMutation({
    mutationFn: createPackage,
    meta: { suppressGlobalError: true },
    onSuccess: async (created) => {
      setBannerError(null)
      setLastPackage({ id: created.id, number: created.packageNumber })
      toast.success(`Spakowano ${created.packageNumber}`)
      form.reset({
        packageTypeId: form.getValues('packageTypeId'),
        packingStationId: form.getValues('packingStationId'),
        packedByEmployeeId: form.getValues('packedByEmployeeId'),
        weightKg: form.getValues('weightKg'),
      })
      await queryClient.invalidateQueries({ queryKey: ['orders'] })
      await queryClient.invalidateQueries({ queryKey: ['packages'] })
      await queryClient.invalidateQueries({ queryKey: ['dashboard'] })
      scanRef.current?.focus()
    },
    onError: (error) => {
      if (isValidationProblem(error)) {
        applyProblemFieldErrors(form.setError, error.problem)
        setBannerError(null)
        return
      }
      if (isApiProblemError(error)) {
        setBannerError({
          title: error.problem.title ?? 'Nie udało się spakować',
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

  const typeOptions = useMemo(
    () => (typesQuery.data ?? []).map((t) => ({ value: t.id, label: `${t.name} (${t.code})` })),
    [typesQuery.data],
  )
  const stationOptions = useMemo(
    () =>
      (stationsQuery.data ?? []).map((s) => ({ value: s.id, label: `${s.name} (${s.code})` })),
    [stationsQuery.data],
  )
  const employeeOptions = useMemo(
    () => (employeesQuery.data ?? []).map((e) => ({ value: e.id, label: e.displayName })),
    [employeesQuery.data],
  )

  function applyScan(raw: string) {
    const value = raw.trim().toLowerCase()
    if (!value) return
    const exact = queue.filter((order) => order.orderNumber.toLowerCase() === value)
    if (exact.length === 1) {
      setSelectedOrderId(exact[0]!.id)
      toast.message(`Wybrano ${exact[0]!.orderNumber}`)
    } else if (exact.length > 1) {
      toast.error('Wiele zamówień o tym numerze - wybierz z kolejki')
    } else {
      toast.error('Nie znaleziono zamówienia (wymagany dokładny numer)')
    }
    setScanValue('')
  }

  function onSubmit(values: PackingFormValues) {
    const order = detailQuery.data
    if (!order || createMutation.isPending) return
    if (!canPackOrder(order.status)) {
      setBannerError({
        title: 'Pakowanie niedostępne',
        detail: packOrderBlockedReason(order.status),
      })
      return
    }

    const items = order.items
      .map((item) => ({
        orderItemId: item.id,
        quantity: qtyOverrides[item.id] ?? item.quantity,
      }))
      .filter((item) => item.quantity > 0)

    if (items.length === 0) {
      setBannerError({
        title: 'Brak pozycji',
        detail: 'Ustaw ilości większe od zera dla co najmniej jednej pozycji.',
      })
      return
    }

    for (const item of order.items) {
      const qty = qtyOverrides[item.id] ?? item.quantity
      if (qty > item.quantity) {
        setBannerError({
          title: 'Ilość przekroczona',
          detail: `${item.productSku}: spakowano ${qty}, zamówiono ${item.quantity}.`,
        })
        return
      }
    }

    createMutation.mutate({
      orderId: order.id,
      packageTypeId: values.packageTypeId,
      packingStationId: values.packingStationId,
      packedByEmployeeId: values.packedByEmployeeId,
      weightKg: values.weightKg,
      items,
    })
  }

  const detail = detailQuery.data

  return (
    <div className={cn('grid gap-5', workstation && 'flex-1 content-start')}>
      {!workstation ? (
        <PageHeader
          title="Stanowisko pakowania"
          description="Kolejka zamówień gotowych do spakowania, weryfikacja ilości, etykieta PDF."
          actions={
            <Button asChild variant="outline" size="sm" className="gap-2">
              <Link to="/work/packing">
                <LayoutGrid className="size-4" />
                Tryb tablet
              </Link>
            </Button>
          }
        />
      ) : null}

      <div className="grid gap-2">
        <Label htmlFor="packing-scan">Skan / szybkie wyszukiwanie</Label>
        <InputGroup className={cn(workstation ? 'h-12 max-w-none' : 'max-w-xl')}>
          <InputGroupAddon>
            <ScanLine />
          </InputGroupAddon>
          <InputGroupInput
            id="packing-scan"
            ref={scanRef}
            value={scanValue}
            onChange={(e) => setScanValue(e.target.value)}
            onKeyDown={(e) => {
              if (e.key === 'Enter') {
                e.preventDefault()
                applyScan(scanValue)
              }
            }}
            placeholder="Numer zamówienia (skaner klinowy / Enter)…"
            className={cn(workstation && 'h-12 text-base')}
            autoComplete="off"
          />
        </InputGroup>
        {!workstation ? (
          <p className="text-muted-foreground text-xs">
            Pole utrzymuje fokus pod skaner klinowy. Brak integracji USB/SDK - tylko wejście
            klawiaturowe.
          </p>
        ) : null}
      </div>

      <div
        className={cn(
          'grid gap-5',
          workstation
            ? 'lg:grid-cols-[minmax(14rem,0.7fr)_minmax(0,1.3fr)] xl:grid-cols-[minmax(14rem,0.9fr)_minmax(0,1.3fr)_minmax(16rem,1fr)]'
            : 'xl:grid-cols-[minmax(16rem,0.85fr)_minmax(0,1.4fr)_minmax(16rem,0.9fr)]',
        )}
      >
        <Card className="gap-0 py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <CardTitle>Kolejka</CardTitle>
            <CardDescription>Przyjęte i w pakowaniu</CardDescription>
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {queueQuery.isLoading || packingQuery.isLoading ? (
              <QueueListSkeleton rows={6} />
            ) : null}
            {!queueQuery.isLoading && queue.length === 0 ? (
              <div className="p-4">
                <OperationalEmptyState
                  icon={<PackageCheck />}
                  title="Kolejka pusta"
                  description="Brak zamówień w statusie Przyjęte / W pakowaniu."
                />
              </div>
            ) : null}
            <ul className="divide-border divide-y">
              {queue.map((order) => (
                <li key={order.id}>
                  <button
                    type="button"
                    className={cn(
                      'hover:bg-muted/50 w-full px-4 text-left transition-colors',
                      workstation ? 'min-h-14 py-3.5' : 'py-3',
                      selectedOrderId === order.id && 'bg-accent/50',
                    )}
                    onClick={() => setSelectedOrderId(order.id)}
                  >
                    <div className="flex items-center justify-between gap-2">
                      <span className="font-medium tabular-nums">{order.orderNumber}</span>
                      <StatusBadge status={order.status} />
                    </div>
                    <p className="text-muted-foreground truncate text-xs">
                      {order.customerName} · {formatMoney(order.totalAmount)}
                    </p>
                  </button>
                </li>
              ))}
            </ul>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="border-b [.border-b]:pb-3">
            <CardTitle>Zamówienie</CardTitle>
            <CardDescription>Sprawdź pozycje przed utworzeniem paczki.</CardDescription>
          </CardHeader>
          <CardContent className="grid gap-4 pt-4">
            {!selectedOrderId ? (
              <OperationalEmptyState
                icon={<PackageCheck />}
                title="Wybierz zamówienie"
                description="Wskaż pozycję z kolejki lub zeskanuj numer."
              />
            ) : detailQuery.isLoading ? (
              <DetailPanelSkeleton variant="packing-order" />
            ) : detailQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Nie udało się pobrać zamówienia</AlertTitle>
                <AlertDescription>
                  {getErrorMessage(detailQuery.error)}
                </AlertDescription>
              </Alert>
            ) : detail ? (
              <>
                <DocumentHeader
                  documentType="Zamówienie"
                  number={detail.orderNumber}
                  status={detail.status}
                  meta={`${detail.customerName} · ${formatDateTime(detail.orderedAtUtc)}`}
                />
                <div className="border-border overflow-hidden rounded-xl border">
                  <table className="w-full text-left text-sm">
                    <thead className="bg-muted/40 text-muted-foreground text-xs">
                      <tr>
                        <th className="px-3 py-2 font-medium">Produkt</th>
                        <th className="px-3 py-2 font-medium">Zamówiono</th>
                        <th className="px-3 py-2 font-medium">Pakuję</th>
                      </tr>
                    </thead>
                    <tbody>
                      {detail.items.map((item) => (
                        <tr key={item.id} className="border-border border-t">
                          <td className="px-3 py-2">
                            <div>{item.productName}</div>
                            <div className="text-muted-foreground text-xs tabular-nums">
                              {item.productSku}
                            </div>
                          </td>
                          <td className="px-3 py-2 tabular-nums">{item.quantity}</td>
                          <td className="px-3 py-2">
                            <Input
                              type="number"
                              min={0}
                              max={item.quantity}
                              disabled={!canPackOrder(detail.status)}
                              className={cn('w-20', workstation ? 'h-11' : 'h-8')}
                              value={qtyOverrides[item.id] ?? item.quantity}
                              onChange={(e) =>
                                setQtyOverrides((prev) => ({
                                  ...prev,
                                  [item.id]: Number(e.target.value),
                                }))
                              }
                            />
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </>
            ) : null}
          </CardContent>
        </Card>

        <Card className={cn(workstation && 'lg:col-span-2 xl:col-span-1')}>
          <CardHeader className="border-b [.border-b]:pb-3">
            <CardTitle>Pakowanie</CardTitle>
            <CardDescription>Stanowisko, typ, operator - potem etykieta.</CardDescription>
          </CardHeader>
          <CardContent className="grid gap-4 pt-4">
            {bannerError ? (
              <Alert variant="destructive">
                <AlertTitle>{bannerError.title}</AlertTitle>
                <AlertDescription>{bannerError.detail}</AlertDescription>
              </Alert>
            ) : null}

            <form className={cn('grid gap-4', workstation && 'sm:grid-cols-2 xl:grid-cols-1')} onSubmit={form.handleSubmit(onSubmit)}>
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
                      placeholder="Wybierz stanowisko…"
                    />
                  )}
                />
                {form.formState.errors.packingStationId ? (
                  <p className="text-destructive text-xs">
                    {form.formState.errors.packingStationId.message}
                  </p>
                ) : null}
              </div>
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
                      placeholder="Wybierz typ…"
                    />
                  )}
                />
                {form.formState.errors.packageTypeId ? (
                  <p className="text-destructive text-xs">
                    {form.formState.errors.packageTypeId.message}
                  </p>
                ) : null}
              </div>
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
                      placeholder="Wybierz operatora…"
                    />
                  )}
                />
                {form.formState.errors.packedByEmployeeId ? (
                  <p className="text-destructive text-xs">
                    {form.formState.errors.packedByEmployeeId.message}
                  </p>
                ) : null}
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
              {detail && !canPackOrder(detail.status) ? (
                <Alert className={cn(workstation && 'sm:col-span-2 xl:col-span-1')}>
                  <AlertTitle>Pakowanie niedostępne</AlertTitle>
                  <AlertDescription>{packOrderBlockedReason(detail.status)}</AlertDescription>
                </Alert>
              ) : null}
              <Button
                type="submit"
                disabled={!detail || !canPackOrder(detail.status) || createMutation.isPending}
                className={cn('w-full', workstation && 'h-12 text-base sm:col-span-2 xl:col-span-1')}
              >
                {createMutation.isPending ? 'Pakowanie…' : 'Utwórz paczkę'}
              </Button>
            </form>

            {lastPackage ? (
              <div className="border-border grid gap-3 rounded-xl border p-3">
                <DocumentHeader
                  documentType="Paczka"
                  number={lastPackage.number}
                  meta="Utworzona w tej sesji"
                />
                <PackageLabelActions
                  packageId={lastPackage.id}
                  packageNumber={lastPackage.number}
                  compact
                />
              </div>
            ) : null}
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
