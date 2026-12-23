import { useEffect, useMemo, useRef, useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link } from '@tanstack/react-router'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { FlaskConical, ScanLine, Truck } from 'lucide-react'
import { toast } from 'sonner'
import { DocumentHeader } from '@/components/DocumentHeader'
import { WorkstationShell } from '@/components/layout/WorkstationShell'
import { LookupCombobox } from '@/components/LookupCombobox'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { QueueListSkeleton } from '@/components/skeletons'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { InputGroup, InputGroupAddon, InputGroupInput } from '@/components/ui/input-group'
import { Label } from '@/components/ui/label'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { fetchEmployeeLookups } from '@/features/packages/api'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import {
  createShipment,
  fetchCarrierLookups,
  fetchPackageLookups,
  fetchShipments,
  fetchSortingZoneLookups,
} from '@/features/shipments/api'
import { getErrorMessage, isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { cn } from '@/lib/utils'
import { canShipPackage, shipPackageBlockedReason } from '@/lib/workflow'

const schema = z.object({
  packageId: z.guid({ error: 'Wybierz paczkę.' }),
  carrierId: z.guid({ error: 'Wybierz przewoźnika.' }),
  sortingZoneId: z.union([z.guid(), z.literal('')]).optional(),
  employeeId: z.union([z.guid(), z.literal('')]).optional(),
})

type FormValues = z.infer<typeof schema>

export function ShippingWorkstationPage() {
  return (
    <WorkstationShell title="Wysyłki" exitTo="/work">
      <ShippingWorkstationBody />
    </WorkstationShell>
  )
}

function ShippingWorkstationBody() {
  const queryClient = useQueryClient()
  const { session, hasPermission } = useSession()
  const canCreate = hasPermission(Permissions.ShipmentsCreate)
  const canSimulate = hasPermission(Permissions.ShipmentsSimulate)
  const { openDiagnostics } = useErrorPresenter()
  const scanRef = useRef<HTMLInputElement>(null)
  const [scanValue, setScanValue] = useState('')
  const [bannerError, setBannerError] = useState<{ title: string; detail: string } | null>(null)
  const [lastTracking, setLastTracking] = useState<string | null>(null)

  const packagesQuery = useQuery({
    queryKey: ['lookups', 'packages'],
    queryFn: fetchPackageLookups,
    refetchInterval: 30_000,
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
  const recentQuery = useQuery({
    queryKey: ['shipments', 'workstation-recent'],
    queryFn: () =>
      fetchShipments({ page: 1, pageSize: 8, sortBy: 'trackingNumber', sortDir: 'desc' }),
    refetchInterval: 30_000,
  })

  const queue = useMemo(
    () =>
      (packagesQuery.data ?? []).filter((p) =>
        canShipPackage(p.status, p.hasActiveShipment),
      ),
    [packagesQuery.data],
  )

  const form = useForm<FormValues>({
    resolver: zodResolver(schema),
    reValidateMode: 'onChange',
    defaultValues: {
      packageId: '',
      carrierId: '',
      sortingZoneId: '',
      employeeId: '',
    },
  })

  const selectedPackageId = form.watch('packageId')

  useEffect(() => {
    scanRef.current?.focus()
  }, [selectedPackageId, lastTracking])

  useEffect(() => {
    if (session?.employeeId) form.setValue('employeeId', session.employeeId)
  }, [session?.employeeId, form])

  useEffect(() => {
    if (carriersQuery.data?.[0]?.id && !form.getValues('carrierId')) {
      form.setValue('carrierId', carriersQuery.data[0].id)
    }
    if (zonesQuery.data?.[0]?.id && !form.getValues('sortingZoneId')) {
      form.setValue('sortingZoneId', zonesQuery.data[0].id)
    }
  }, [carriersQuery.data, zonesQuery.data, form])

  useEffect(() => {
    if (!queue.length) return
    const current = form.getValues('packageId')
    if (!current || !queue.some((p) => p.id === current)) {
      form.setValue('packageId', queue[0]!.id)
    }
  }, [queue, form])

  const createMutation = useMutation({
    mutationFn: createShipment,
    meta: { suppressGlobalError: true },
    onSuccess: async (created) => {
      setBannerError(null)
      setLastTracking(created.trackingNumber)
      toast.success(`Utworzono ${created.trackingNumber}`)
      form.setValue('packageId', '')
      await queryClient.invalidateQueries({ queryKey: ['shipments'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'packages'] })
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
          title: error.problem.title ?? 'Nie udało się utworzyć wysyłki',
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

  const carrierOptions = useMemo(
    () => (carriersQuery.data ?? []).map((c) => ({ value: c.id, label: c.name })),
    [carriersQuery.data],
  )
  const zoneOptions = useMemo(
    () => (zonesQuery.data ?? []).map((z) => ({ value: z.id, label: `${z.code} - ${z.name}` })),
    [zonesQuery.data],
  )
  const employeeOptions = useMemo(
    () => (employeesQuery.data ?? []).map((e) => ({ value: e.id, label: e.displayName })),
    [employeesQuery.data],
  )

  function applyScan(raw: string) {
    const value = raw.trim().toLowerCase()
    if (!value) return
    const all = packagesQuery.data ?? []
    const exact = all.filter(
      (p) =>
        p.packageNumber.toLowerCase() === value || p.orderNumber.toLowerCase() === value,
    )
    if (exact.length === 1) {
      const hit = exact[0]!
      if (!canShipPackage(hit.status, hit.hasActiveShipment)) {
        toast.error(
          hit.hasActiveShipment
            ? 'Paczka ma już aktywną wysyłkę.'
            : shipPackageBlockedReason(hit.status),
        )
        setScanValue('')
        return
      }
      form.setValue('packageId', hit.id)
      toast.message(`Wybrano ${hit.packageNumber}`)
    } else if (exact.length > 1) {
      toast.error('Wiele dopasowań - wybierz z kolejki')
    } else {
      toast.error('Nie znaleziono paczki (wymagany dokładny numer)')
    }
    setScanValue('')
  }

  function onSubmit(values: FormValues) {
    if (!canCreate || createMutation.isPending) return
    createMutation.mutate({
      packageId: values.packageId,
      carrierId: values.carrierId,
      sortingZoneId: values.sortingZoneId || null,
      employeeId: values.employeeId || null,
    })
  }

  const selected = queue.find((p) => p.id === selectedPackageId)

  return (
    <div className="grid flex-1 gap-4">
      <div className="flex flex-wrap items-center gap-2">
        {!canCreate ? (
          <Badge variant="secondary" className="h-8 w-fit px-2.5 text-xs">
            Tylko podgląd - brak uprawnień do tworzenia wysyłek
          </Badge>
        ) : null}
        {canSimulate ? (
          <Button asChild variant="outline" size="sm" className="gap-2">
            <Link to="/work/shipping-simulator">
              <FlaskConical className="size-4" />
              Symulator scenariuszy
            </Link>
          </Button>
        ) : null}
      </div>

      <div className="grid gap-2">
        <Label htmlFor="shipping-scan">Skan paczki do wydania</Label>
        <InputGroup className="h-12">
          <InputGroupAddon>
            <ScanLine />
          </InputGroupAddon>
          <InputGroupInput
            id="shipping-scan"
            ref={scanRef}
            value={scanValue}
            onChange={(e) => setScanValue(e.target.value)}
            onKeyDown={(e) => {
              if (e.key === 'Enter') {
                e.preventDefault()
                applyScan(scanValue)
              }
            }}
            placeholder="Numer paczki…"
            className="h-12 text-base"
            autoComplete="off"
          />
        </InputGroup>
      </div>

      <div className="grid gap-4 xl:grid-cols-[minmax(14rem,0.9fr)_minmax(0,1.2fr)_minmax(14rem,0.9fr)]">
        <Card className="gap-0 py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <CardTitle>Do wysyłki</CardTitle>
            <CardDescription>Paczki bez aktywnej wysyłki</CardDescription>
          </CardHeader>
          <CardContent className="max-h-[28rem] overflow-y-auto px-0 pt-0">
            {packagesQuery.isLoading ? (
              <QueueListSkeleton rows={5} withStatus={false} />
            ) : null}
            {!packagesQuery.isLoading && queue.length === 0 ? (
              <div className="p-4">
                <OperationalEmptyState
                  icon={<Truck />}
                  title="Kolejka pusta"
                  description="Wszystkie paczki mają już wysyłkę albo brak paczek."
                />
              </div>
            ) : null}
            <ul className="divide-border divide-y">
              {queue.map((pkg) => (
                <li key={pkg.id}>
                  <button
                    type="button"
                    className={cn(
                      'hover:bg-muted/50 min-h-14 w-full px-4 py-3.5 text-left transition-colors',
                      selectedPackageId === pkg.id && 'bg-accent/50',
                    )}
                    onClick={() => form.setValue('packageId', pkg.id)}
                  >
                    <span className="font-medium tabular-nums">{pkg.packageNumber}</span>
                    <p className="text-muted-foreground truncate text-xs">{pkg.orderNumber}</p>
                  </button>
                </li>
              ))}
            </ul>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="border-b [.border-b]:pb-3">
            <CardTitle>Utwórz wysyłkę</CardTitle>
            <CardDescription>
              Tracking wewnętrzny - bez integracji z zewnętrznym przewoźnikiem.
            </CardDescription>
          </CardHeader>
          <CardContent className="grid gap-4 pt-4">
            {bannerError ? (
              <Alert variant="destructive">
                <AlertTitle>{bannerError.title}</AlertTitle>
                <AlertDescription>{bannerError.detail}</AlertDescription>
              </Alert>
            ) : null}
            {lastTracking ? (
              <DocumentHeader
                documentType="Wysyłka"
                number={lastTracking}
                meta="Utworzona w tej sesji"
              />
            ) : null}
            {selected ? (
              <p className="text-sm">
                Paczka <span className="font-medium tabular-nums">{selected.packageNumber}</span>
                <span className="text-muted-foreground"> · {selected.orderNumber}</span>
              </p>
            ) : null}

            <form className="grid gap-4" onSubmit={form.handleSubmit(onSubmit)}>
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
                      placeholder="Wybierz…"
                    />
                  )}
                />
              </div>
              <div className="grid gap-2">
                <Label>Strefa (opcjonalnie)</Label>
                <Controller
                  control={form.control}
                  name="sortingZoneId"
                  render={({ field }) => (
                    <LookupCombobox
                      value={field.value ?? ''}
                      onChange={field.onChange}
                      options={zoneOptions}
                      placeholder="Strefa…"
                    />
                  )}
                />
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
                      placeholder="Operator…"
                    />
                  )}
                />
              </div>
              <Button
                type="submit"
                className="h-12 text-base"
                disabled={!canCreate || !selectedPackageId || createMutation.isPending}
              >
                {createMutation.isPending ? 'Tworzenie…' : 'Utwórz wysyłkę'}
              </Button>
            </form>
          </CardContent>
        </Card>

        <Card className="gap-0 py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <CardTitle>Ostatnie wysyłki</CardTitle>
            <CardDescription>Rejestr z API</CardDescription>
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {(recentQuery.data?.items ?? []).length === 0 ? (
              <p className="text-muted-foreground px-4 py-3 text-sm">Brak wysyłek.</p>
            ) : (
              <ul className="divide-border divide-y">
                {(recentQuery.data?.items ?? []).map((s) => (
                  <li key={s.id} className="px-4 py-3 text-sm">
                    <p className="font-medium tabular-nums">{s.trackingNumber}</p>
                    <p className="text-muted-foreground text-xs">
                      {s.packageNumber} · {s.carrierName}
                    </p>
                  </li>
                ))}
              </ul>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
