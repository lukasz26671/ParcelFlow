import { useEffect, useMemo, useRef, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ScanLine, Workflow, X } from 'lucide-react'
import { toast } from 'sonner'
import { WorkstationShell } from '@/components/layout/WorkstationShell'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { StatusBadge } from '@/components/StatusBadge'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { InputGroup, InputGroupAddon, InputGroupInput } from '@/components/ui/input-group'
import { Label } from '@/components/ui/label'
import { ButtonGridSkeleton, QueueListSkeleton, StatusRowsSkeleton } from '@/components/skeletons'
import {
  fetchConveyorLines,
  setConveyorStatus,
  simulateSort,
  type AssignSortResult,
} from '@/features/conveyors/api'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { fetchPackageLookups, fetchSortingZoneLookups } from '@/features/shipments/api'
import { getErrorMessage } from '@/lib/api/errors'
import { statusLabel } from '@/lib/status'
import { canSortPackage, sortPackageBlockedReason } from '@/lib/workflow'
import { cn } from '@/lib/utils'

type RecentSort = AssignSortResult & { at: string }

function zoneCountLabel(n: number) {
  if (n === 1) return '1 strefa'
  const last = n % 10
  const teen = n % 100 >= 12 && n % 100 <= 14
  return last >= 2 && last <= 4 && !teen ? `${n} strefy` : `${n} stref`
}

export function SortingWorkstationPage() {
  return (
    <WorkstationShell title="Sortownia" exitTo="/work">
      <SortingWorkstationBody />
    </WorkstationShell>
  )
}

function SortingWorkstationBody() {
  const queryClient = useQueryClient()
  const { hasPermission } = useSession()
  const canAssign = hasPermission(Permissions.SortationAssign)
  const scanRef = useRef<HTMLInputElement>(null)
  const [scanValue, setScanValue] = useState('')
  const [selectedPackageId, setSelectedPackageId] = useState<string | null>(null)
  const [pickedZoneId, setSelectedZoneId] = useState<string | null>(null)
  const [recent, setRecent] = useState<RecentSort[]>([])

  const linesQuery = useQuery({ queryKey: ['conveyors'], queryFn: fetchConveyorLines })
  const packagesQuery = useQuery({
    queryKey: ['lookups', 'packages'],
    queryFn: fetchPackageLookups,
    refetchInterval: 30_000,
  })
  const zonesQuery = useQuery({
    queryKey: ['lookups', 'sorting-zones'],
    queryFn: fetchSortingZoneLookups,
  })

  const lines = linesQuery.data ?? []
  const anyRunning = lines.some((l) => l.status === 'Running')
  const packages = useMemo(
    () => (packagesQuery.data ?? []).filter((p) => canSortPackage(p.status)),
    [packagesQuery.data],
  )
  const zones = useMemo(() => zonesQuery.data ?? [], [zonesQuery.data])
  // Domyślnie pierwsza strefa, dopóki użytkownik nie wybierze innej.
  const selectedZoneId = pickedZoneId ?? zones[0]?.id ?? null
  const selectedZone = zones.find((z) => z.id === selectedZoneId) ?? null
  const selectedPackage = packages.find((p) => p.id === selectedPackageId) ?? null

  useEffect(() => {
    scanRef.current?.focus()
  }, [selectedPackageId, recent.length])

  const statusMutation = useMutation({
    mutationFn: ({ id, status }: { id: string; status: string }) => setConveyorStatus(id, status),
    meta: { suppressGlobalError: true },
    onSuccess: async (line) => {
      toast.success(`${line.name}: ${statusLabel(line.status)}`)
      await queryClient.invalidateQueries({ queryKey: ['conveyors'] })
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, 'Operacja nie powiodła się.'))
    },
  })

  const sortMutation = useMutation({
    mutationFn: () => simulateSort(selectedPackageId!, selectedZoneId!),
    meta: { suppressGlobalError: true },
    onSuccess: async (result) => {
      toast.success(`${result.packageNumber} → ${result.sortingZoneCode}`)
      setRecent((prev) => [{ ...result, at: new Date().toISOString() }, ...prev].slice(0, 8))
      setSelectedPackageId(null)
      setScanValue('')
      await queryClient.invalidateQueries({ queryKey: ['packages'] })
      await queryClient.invalidateQueries({ queryKey: ['shipments'] })
      await queryClient.invalidateQueries({ queryKey: ['lookups', 'packages'] })
      scanRef.current?.focus()
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, 'Operacja nie powiodła się.'))
      scanRef.current?.focus()
    },
  })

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
      if (!canSortPackage(hit.status)) {
        toast.error(sortPackageBlockedReason(hit.status))
        setScanValue('')
        return
      }
      setSelectedPackageId(hit.id)
      toast.message(`Wybrano ${hit.packageNumber}`)
      setScanValue('')
      return
    }
    if (exact.length > 1) {
      toast.error('Wiele paczek o tym samym numerze - wybierz z kolejki')
      setScanValue('')
      return
    }
    toast.error('Nie znaleziono paczki (wymagany dokładny numer)')
    setScanValue('')
  }

  const queue = useMemo(() => packages.slice(0, 40), [packages])

  const runningCount = lines.filter((l) => l.status === 'Running').length

  return (
    <div className="grid flex-1 content-start gap-4">
      <div className="grid gap-3 lg:grid-cols-[minmax(0,1fr)_auto] lg:items-end">
        <div className="grid gap-2">
          <Label htmlFor="sorting-scan" className="text-sm font-medium">
            Skan numeru paczki lub zamówienia
          </Label>
          <InputGroup className="h-14">
            <InputGroupAddon>
              <ScanLine className="size-5" />
            </InputGroupAddon>
            <InputGroupInput
              id="sorting-scan"
              ref={scanRef}
              value={scanValue}
              onChange={(e) => setScanValue(e.target.value)}
              onKeyDown={(e) => {
                if (e.key === 'Enter') {
                  e.preventDefault()
                  applyScan(scanValue)
                }
              }}
              placeholder="Zeskanuj kod lub wpisz numer i zatwierdź Enterem…"
              className="h-14 text-lg"
              autoComplete="off"
            />
          </InputGroup>
        </div>
        <div className="flex flex-wrap items-center gap-2 lg:pb-2">
          <Badge
            variant={anyRunning ? 'secondary' : 'outline'}
            className={cn('h-8 px-3 text-xs', anyRunning && 'text-[var(--pf-signal)]')}
          >
            {linesQuery.isLoading ? 'Linie…' : `Linie w pracy: ${runningCount}/${lines.length}`}
          </Badge>
          <Badge variant="outline" className="h-8 px-3 text-xs">
            Tryb symulacji
          </Badge>
          {!canAssign ? (
            <Badge variant="secondary" className="h-8 px-3 text-xs">
              Tylko podgląd - brak uprawnień do przypisywania
            </Badge>
          ) : null}
        </div>
      </div>

      {!linesQuery.isLoading && !anyRunning ? (
        <Alert>
          <AlertTitle>Brak linii w pracy</AlertTitle>
          <AlertDescription>
            Uruchom linię (status „Praca”) w panelu linii poniżej, aby przypisywać paczki do stref.
          </AlertDescription>
        </Alert>
      ) : null}

      <div className="grid items-start gap-4 lg:grid-cols-[minmax(17rem,22rem)_minmax(0,1fr)]">
        <Card className="gap-0 py-0 lg:sticky lg:top-20 lg:self-stretch">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <CardTitle className="flex items-center justify-between gap-2">
              Kolejka paczek
              {!packagesQuery.isLoading && !packagesQuery.isError ? (
                <Badge variant="secondary" className="tabular-nums">
                  {queue.length}
                </Badge>
              ) : null}
            </CardTitle>
            <CardDescription>Wybierz paczkę lub zeskanuj jej numer</CardDescription>
          </CardHeader>
          <CardContent className="max-h-[32rem] overflow-y-auto px-0 pt-0 lg:max-h-[calc(100svh-17rem)]">
            {packagesQuery.isLoading ? <QueueListSkeleton rows={6} /> : null}
            {packagesQuery.isError ? (
              <div className="p-4">
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać kolejki</AlertTitle>
                  <AlertDescription className="flex flex-wrap items-center gap-2">
                    {getErrorMessage(packagesQuery.error)}
                    <Button type="button" size="sm" variant="outline" onClick={() => void packagesQuery.refetch()}>
                      Ponów
                    </Button>
                  </AlertDescription>
                </Alert>
              </div>
            ) : null}
            {!packagesQuery.isLoading && !packagesQuery.isError && queue.length === 0 ? (
              <div className="p-4">
                <OperationalEmptyState
                  variant="embedded"
                  icon={<Workflow />}
                  title="Brak paczek do sortowania"
                  description="Paczki pojawią się tutaj po spakowaniu zamówienia."
                />
              </div>
            ) : null}
            <ul className="divide-border divide-y">
              {queue.map((pkg) => (
                <li key={pkg.id}>
                  <button
                    type="button"
                    aria-pressed={selectedPackageId === pkg.id}
                    className={cn(
                      'hover:bg-muted/50 flex min-h-16 w-full items-center justify-between gap-3 border-l-4 border-transparent px-4 py-3 text-left transition-colors',
                      selectedPackageId === pkg.id && 'bg-accent/50 border-primary',
                    )}
                    onClick={() => setSelectedPackageId(pkg.id)}
                  >
                    <span className="min-w-0">
                      <span className="block font-medium tabular-nums">{pkg.packageNumber}</span>
                      <span className="text-muted-foreground block truncate text-xs">
                        Zamówienie {pkg.orderNumber}
                      </span>
                    </span>
                    {pkg.hasActiveShipment ? (
                      <Badge variant="secondary" className="shrink-0 text-[11px]">
                        Wysyłka w toku
                      </Badge>
                    ) : null}
                  </button>
                </li>
              ))}
            </ul>
          </CardContent>
        </Card>

        <div className="grid min-w-0 content-start gap-4 lg:contents">
          <Card className="lg:col-start-2">
            <CardHeader className="border-b [.border-b]:pb-3">
              <CardTitle>Przypisz do strefy</CardTitle>
              <CardDescription>Wybierz strefę docelową dla paczki i zatwierdź.</CardDescription>
            </CardHeader>
            <CardContent className="grid gap-4 pt-4">
              <div className="bg-muted/40 flex min-h-20 items-center justify-between gap-3 rounded-xl px-4 py-3">
                {selectedPackage ? (
                  <>
                    <div className="min-w-0">
                      <p className="text-muted-foreground text-xs">Wybrana paczka</p>
                      <p className="truncate text-2xl font-semibold tabular-nums">
                        {selectedPackage.packageNumber}
                      </p>
                      <p className="text-muted-foreground truncate text-xs">
                        Zamówienie {selectedPackage.orderNumber}
                      </p>
                    </div>
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon"
                      className="size-11 shrink-0"
                      aria-label="Odznacz paczkę"
                      onClick={() => setSelectedPackageId(null)}
                    >
                      <X className="size-5" />
                    </Button>
                  </>
                ) : (
                  <p className="text-muted-foreground text-sm">
                    Wybierz paczkę z kolejki lub zeskanuj jej numer.
                  </p>
                )}
              </div>
              {zonesQuery.isLoading ? <ButtonGridSkeleton count={6} /> : null}
              {zonesQuery.isError ? (
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać stref</AlertTitle>
                  <AlertDescription>{getErrorMessage(zonesQuery.error)}</AlertDescription>
                </Alert>
              ) : null}
              {!zonesQuery.isLoading && !zonesQuery.isError && zones.length === 0 ? (
                <OperationalEmptyState
                  variant="embedded"
                  icon={<Workflow />}
                  title="Brak stref sortowania"
                  description="Skonfiguruj strefy w module sortowni."
                />
              ) : null}
              <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 xl:grid-cols-4">
                {zones.map((zone) => (
                  <Button
                    key={zone.id}
                    type="button"
                    variant={selectedZoneId === zone.id ? 'default' : 'outline'}
                    aria-pressed={selectedZoneId === zone.id}
                    className="h-20 flex-col gap-1 rounded-xl text-xl"
                    onClick={() => setSelectedZoneId(zone.id)}
                  >
                    <span className="font-semibold tabular-nums">{zone.code}</span>
                    <span className="max-w-full truncate text-xs font-normal opacity-80">
                      {zone.name}
                    </span>
                  </Button>
                ))}
              </div>
              <Button
                type="button"
                size="lg"
                className="h-14 text-base"
                disabled={
                  !canAssign ||
                  !selectedPackageId ||
                  !selectedZoneId ||
                  !anyRunning ||
                  sortMutation.isPending
                }
                onClick={() => sortMutation.mutate()}
              >
                {sortMutation.isPending
                  ? 'Przypisywanie…'
                  : selectedPackage && selectedZone
                    ? `Przypisz ${selectedPackage.packageNumber} → ${selectedZone.code}`
                    : 'Przypisz do strefy'}
              </Button>
            </CardContent>
          </Card>

          <div className="grid items-start gap-4 lg:col-span-2 lg:grid-cols-2 lg:items-stretch">
            <Card>
              <CardHeader className="border-b [.border-b]:pb-3">
                <CardTitle>Linie przenośnika</CardTitle>
                <CardDescription>Zmień stan linii przyciskami poniżej.</CardDescription>
              </CardHeader>
              <CardContent className="grid gap-3 pt-4">
                {linesQuery.isLoading ? <StatusRowsSkeleton rows={2} /> : null}
                {linesQuery.isError ? (
                  <Alert variant="destructive">
                    <AlertTitle>Nie udało się pobrać linii</AlertTitle>
                    <AlertDescription className="flex flex-wrap items-center gap-2">
                      {getErrorMessage(linesQuery.error)}
                      <Button type="button" size="sm" variant="outline" onClick={() => void linesQuery.refetch()}>
                        Ponów
                      </Button>
                    </AlertDescription>
                  </Alert>
                ) : null}
                {!linesQuery.isLoading && !linesQuery.isError && lines.length === 0 ? (
                  <OperationalEmptyState
                    variant="embedded"
                    icon={<Workflow />}
                    title="Brak linii"
                    description="Nie skonfigurowano jeszcze żadnej linii przenośnika."
                  />
                ) : null}
                {lines.map((line) => (
                  <div key={line.id} className="border-border grid gap-3 rounded-xl border p-3">
                    <div className="flex items-center justify-between gap-2">
                      <div className="min-w-0">
                        <p className="truncate font-medium">{line.name}</p>
                        <p className="text-muted-foreground text-xs">
                          {line.code} · {zoneCountLabel(line.zoneCount)}
                        </p>
                      </div>
                      <StatusBadge status={line.status} />
                    </div>
                    <div className="grid grid-cols-2 gap-2 sm:grid-cols-4 xl:grid-cols-2">
                      {(['Running', 'Idle', 'Faulted', 'Offline'] as const).map((status) => (
                        <Button
                          key={status}
                          type="button"
                          size="sm"
                          className="min-h-11"
                          variant={line.status === status ? 'default' : 'outline'}
                          disabled={!canAssign || statusMutation.isPending}
                          onClick={() => statusMutation.mutate({ id: line.id, status })}
                        >
                          {statusLabel(status)}
                        </Button>
                      ))}
                    </div>
                  </div>
                ))}
              </CardContent>
            </Card>

            <Card className="gap-0 py-0">
              <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
                <CardTitle>Ostatnio obsłużone</CardTitle>
                <CardDescription>Potwierdzenia z tej sesji</CardDescription>
              </CardHeader>
              <CardContent className="px-0 pt-0">
                {recent.length === 0 ? (
                  <div className="p-4">
                    <OperationalEmptyState
                      variant="embedded"
                      icon={<Workflow />}
                      title="Nic jeszcze nie przypisano"
                      description="Po przypisaniu paczki do strefy pojawi się tutaj potwierdzenie."
                    />
                  </div>
                ) : (
                  <ul className="divide-border divide-y">
                    {recent.map((item, index) => (
                      <li
                        key={`${item.packageId}-${index}`}
                        className="flex items-center justify-between gap-3 px-4 py-3 text-sm"
                      >
                        <p className="font-medium tabular-nums">
                          {item.packageNumber} → {item.sortingZoneCode}
                        </p>
                        <p className="text-muted-foreground text-xs tabular-nums">
                          {new Date(item.at).toLocaleTimeString('pl-PL')}
                        </p>
                      </li>
                    ))}
                  </ul>
                )}
              </CardContent>
            </Card>
          </div>
        </div>
      </div>
    </div>
  )
}
