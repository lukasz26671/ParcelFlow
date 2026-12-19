import { useEffect, useMemo, useRef, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ScanLine, Workflow } from 'lucide-react'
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
import { BlockCardsSkeleton } from '@/components/skeletons'
import {
  fetchConveyorLines,
  setConveyorStatus,
  simulateSort,
  type AssignSortResult,
} from '@/features/conveyors/api'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { fetchPackageLookups, fetchSortingZoneLookups } from '@/features/shipments/api'
import { isApiProblemError } from '@/lib/api/errors'
import { statusLabel } from '@/lib/status'
import { canSortPackage, sortPackageBlockedReason } from '@/lib/workflow'
import { cn } from '@/lib/utils'

type RecentSort = AssignSortResult & { at: string }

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
      toast.error(isApiProblemError(error) ? (error.problem.detail ?? error.message) : 'Błąd')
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
      toast.error(isApiProblemError(error) ? (error.problem.detail ?? error.message) : 'Błąd')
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

  return (
    <div className="grid flex-1 gap-4">
      <div className="flex flex-wrap items-center gap-2">
        <Badge variant="outline" className="h-8 px-2.5 text-xs">
          Symulacja sortowni - nie linia fizyczna
        </Badge>
        {!canAssign ? (
          <Badge variant="secondary" className="h-8 px-2.5 text-xs">
            Tylko podgląd (brak Sortation.Assign)
          </Badge>
        ) : null}
      </div>

      <div className="grid gap-2">
        <Label htmlFor="sorting-scan">Skan numeru paczki</Label>
        <InputGroup className="h-12">
          <InputGroupAddon>
            <ScanLine />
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
            placeholder="Numer paczki / zamówienia…"
            className="h-12 text-base"
            autoComplete="off"
          />
        </InputGroup>
      </div>

      <div className="grid gap-4 xl:grid-cols-[minmax(14rem,0.9fr)_minmax(0,1.2fr)_minmax(14rem,0.9fr)]">
        <Card className="gap-0 py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <CardTitle>Kolejka paczek</CardTitle>
            <CardDescription>Wybierz lub zeskanuj</CardDescription>
          </CardHeader>
          <CardContent className="max-h-[28rem] overflow-y-auto px-0 pt-0">
            {packagesQuery.isLoading ? <BlockCardsSkeleton count={3} /> : null}
            {!packagesQuery.isLoading && queue.length === 0 ? (
              <div className="p-4">
                <OperationalEmptyState
                  icon={<Workflow />}
                  title="Brak paczek"
                  description="Spakuj zamówienie, zanim przypiszesz strefę."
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
                    onClick={() => setSelectedPackageId(pkg.id)}
                  >
                    <div className="flex items-center justify-between gap-2">
                      <span className="font-medium tabular-nums">{pkg.packageNumber}</span>
                      {pkg.hasActiveShipment ? (
                        <span className="text-muted-foreground text-[11px]">Wysyłka</span>
                      ) : null}
                    </div>
                    <p className="text-muted-foreground truncate text-xs">{pkg.orderNumber}</p>
                  </button>
                </li>
              ))}
            </ul>
          </CardContent>
        </Card>

        <div className="grid gap-4">
          <Card>
            <CardHeader className="border-b [.border-b]:pb-3">
              <CardTitle>Strefa docelowa</CardTitle>
              <CardDescription>
                {selectedPackage
                  ? `Paczka ${selectedPackage.packageNumber}`
                  : 'Wybierz paczkę z kolejki lub skanu'}
              </CardDescription>
            </CardHeader>
            <CardContent className="grid gap-3 pt-4">
              {!anyRunning ? (
                <Alert>
                  <AlertTitle>Brak linii w pracy</AlertTitle>
                  <AlertDescription>
                    Uruchom linię (status „Praca”) w panelu symulatora po prawej.
                  </AlertDescription>
                </Alert>
              ) : null}
              <div className="grid gap-2 sm:grid-cols-2">
                {zones.map((zone) => (
                  <Button
                    key={zone.id}
                    type="button"
                    variant={selectedZoneId === zone.id ? 'default' : 'outline'}
                    className="h-14 flex-col gap-0.5 text-base"
                    onClick={() => setSelectedZoneId(zone.id)}
                  >
                    <span className="font-semibold tabular-nums">{zone.code}</span>
                    <span className="text-xs font-normal opacity-80">{zone.name}</span>
                  </Button>
                ))}
              </div>
              <Button
                type="button"
                className="h-12 text-base"
                disabled={
                  !canAssign ||
                  !selectedPackageId ||
                  !selectedZoneId ||
                  !anyRunning ||
                  sortMutation.isPending
                }
                onClick={() => sortMutation.mutate()}
              >
                {sortMutation.isPending ? 'Przypisywanie…' : 'Przypisz do strefy'}
              </Button>
            </CardContent>
          </Card>

          <Card className="gap-0 py-0">
            <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
              <CardTitle>Ostatnio obsłużone</CardTitle>
            </CardHeader>
            <CardContent className="px-0 pt-0">
              {recent.length === 0 ? (
                <p className="text-muted-foreground px-4 py-3 text-sm">
                  Po przypisaniu pojawią się tu potwierdzenia z tej sesji.
                </p>
              ) : (
                <ul className="divide-border divide-y">
                  {recent.map((item, index) => (
                    <li key={`${item.packageId}-${index}`} className="px-4 py-3 text-sm">
                      <p className="font-medium tabular-nums">
                        {item.packageNumber} → {item.sortingZoneCode}
                      </p>
                      <p className="text-muted-foreground text-xs">
                        {new Date(item.at).toLocaleTimeString('pl-PL')}
                      </p>
                    </li>
                  ))}
                </ul>
              )}
            </CardContent>
          </Card>
        </div>

        <Card>
          <CardHeader className="border-b [.border-b]:pb-3">
            <CardTitle>Linie (symulator)</CardTitle>
            <CardDescription>Status linii na hali - nie PLC.</CardDescription>
          </CardHeader>
          <CardContent className="grid gap-3 pt-4">
            {linesQuery.isLoading ? <BlockCardsSkeleton count={2} /> : null}
            {lines.map((line) => (
              <div key={line.id} className="border-border grid gap-2 rounded-xl border p-3">
                <div className="flex items-center justify-between gap-2">
                  <div>
                    <p className="font-medium">{line.name}</p>
                    <p className="text-muted-foreground text-xs">
                      {line.code} · {line.zoneCount} stref
                    </p>
                  </div>
                  <StatusBadge status={line.status} />
                </div>
                <div className="flex flex-wrap gap-2">
                  {(['Running', 'Idle', 'Faulted', 'Offline'] as const).map((status) => (
                    <Button
                      key={status}
                      type="button"
                      size="sm"
                      className="min-h-10"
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
      </div>
    </div>
  )
}
