import { useEffect, useMemo, useState } from 'react'
import { Link } from '@tanstack/react-router'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { FlaskConical, Pause, Play, Square } from 'lucide-react'
import { toast } from 'sonner'
import { EntityLink } from '@/components/EntityLink'
import { WorkstationShell } from '@/components/layout/WorkstationShell'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { Switch } from '@/components/ui/switch'
import {
  fetchShipmentSimulationStatus,
  pauseShipmentSimulation,
  resumeShipmentSimulation,
  startShipmentSimulation,
  stopShipmentSimulation,
} from '@/features/shipments/api'
import type {
  ShipmentSimulationMode,
  ShipmentSimulationStatus,
} from '@/features/shipments/simulation-types'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { isApiProblemError } from '@/lib/api/errors'
import { statusLabel } from '@/lib/status'
import { cn } from '@/lib/utils'

const SIM_QUERY_KEY = ['shipment-simulation', 'status'] as const

function toDateInputValue(iso: string | null | undefined) {
  if (!iso) return ''
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return ''
  return d.toISOString().slice(0, 10)
}

function fromDateInputValue(value: string) {
  if (!value) return null
  return `${value}T00:00:00.000Z`
}

export function ShipmentSimulatorPage() {
  return (
    <WorkstationShell title="Symulator wysyłek" exitTo="/work/shipping">
      <ShipmentSimulatorBody />
    </WorkstationShell>
  )
}

function ShipmentSimulatorBody() {
  const queryClient = useQueryClient()
  const { hasPermission } = useSession()
  const canSimulate = hasPermission(Permissions.ShipmentsSimulate)

  const [mode, setMode] = useState<ShipmentSimulationMode>('Live')
  const [rangeFrom, setRangeFrom] = useState('')
  const [rangeTo, setRangeTo] = useState('')
  const [seed, setSeed] = useState('')
  const [speed, setSpeed] = useState('4')
  const [maxPerTick, setMaxPerTick] = useState('25')
  const [configHydrated, setConfigHydrated] = useState(false)
  /** After user flips Live/Historical (or dates), don't let polling resurrect the last run's mode. */
  const [configDirty, setConfigDirty] = useState(false)

  const statusQuery = useQuery({
    queryKey: SIM_QUERY_KEY,
    queryFn: fetchShipmentSimulationStatus,
    enabled: canSimulate,
    refetchInterval: (query) => {
      const status = query.state.data?.status
      return status === 'Running' ? 2_000 : 8_000
    },
  })

  const status = statusQuery.data

  const syncFromStatus = (next: ShipmentSimulationStatus, forceConfig = false) => {
    if (!forceConfig && (configHydrated || configDirty)) return
    if (next.mode === 'Live' || next.mode === 'Historical') {
      setMode(next.mode)
    }
    setRangeFrom(toDateInputValue(next.rangeFromUtc))
    setRangeTo(toDateInputValue(next.rangeToUtc))
    setSeed(String(next.seed))
    setSpeed(String(next.speedMultiplier))
    setMaxPerTick(String(next.maxShipmentsPerTick))
    setConfigHydrated(true)
    if (forceConfig) setConfigDirty(false)
  }

  useEffect(() => {
    if (status && !configHydrated && !configDirty) {
      syncFromStatus(status, true)
    }
  }, [status, configHydrated, configDirty])

  function selectLiveMode() {
    setMode('Live')
    setConfigDirty(true)
  }

  function selectHistoricalMode() {
    setMode('Historical')
    setConfigDirty(true)
    if (!rangeFrom || !rangeTo) {
      const today = new Date().toISOString().slice(0, 10)
      const weekAgo = new Date(Date.now() - 6 * 24 * 60 * 60 * 1000).toISOString().slice(0, 10)
      if (!rangeFrom) setRangeFrom(weekAgo)
      if (!rangeTo) setRangeTo(today)
    }
  }

  const startMutation = useMutation({
    mutationFn: startShipmentSimulation,
    onSuccess: (data) => {
      queryClient.setQueryData(SIM_QUERY_KEY, data)
      syncFromStatus(data, true)
      toast.success(
        data.mode === 'Live'
          ? 'Symulacja na żywo uruchomiona (czas rzeczywisty UTC)'
          : 'Symulacja historyczna uruchomiona',
      )
    },
    onError: (error) => {
      toast.error(isApiProblemError(error) ? error.problem.detail : 'Nie udało się uruchomić symulacji')
    },
  })

  const pauseMutation = useMutation({
    mutationFn: pauseShipmentSimulation,
    onSuccess: (data) => {
      queryClient.setQueryData(SIM_QUERY_KEY, data)
      toast.message('Symulacja wstrzymana')
    },
    onError: (error) => {
      toast.error(isApiProblemError(error) ? error.problem.detail : 'Nie udało się wstrzymać')
    },
  })

  const resumeMutation = useMutation({
    mutationFn: resumeShipmentSimulation,
    onSuccess: (data) => {
      queryClient.setQueryData(SIM_QUERY_KEY, data)
      toast.message('Symulacja wznowiona')
    },
    onError: (error) => {
      toast.error(isApiProblemError(error) ? error.problem.detail : 'Nie udało się wznowić')
    },
  })

  const stopMutation = useMutation({
    mutationFn: stopShipmentSimulation,
    onSuccess: (data) => {
      queryClient.setQueryData(SIM_QUERY_KEY, data)
      toast.message('Symulacja zatrzymana')
    },
    onError: (error) => {
      toast.error(isApiProblemError(error) ? error.problem.detail : 'Nie udało się zatrzymać')
    },
  })

  const busy =
    startMutation.isPending ||
    pauseMutation.isPending ||
    resumeMutation.isPending ||
    stopMutation.isPending

  const runStatus = status?.status ?? 'Idle'
  const isRunning = runStatus === 'Running'
  const isPaused = runStatus === 'Paused'
  const isActive = isRunning || isPaused
  const canEditConfig = canSimulate && !isActive && !busy
  const canStart = canEditConfig

  const scenarioBreakdown = useMemo(() => {
    if (!status) return null
    return [
      { label: 'Dostarczone', value: status.deliveredCount, tone: 'ok' as const },
      { label: 'Zwroty', value: status.returnedCount, tone: 'bad' as const },
      { label: 'Incydenty', value: status.exceptionCount, tone: 'warn' as const },
    ]
  }, [status])

  function buildStartPayload() {
    const speedValue = Number(speed) || 1
    const maxValue = Number(maxPerTick) || 25
    const seedValue = seed.trim() ? Number(seed) : null
    if (mode === 'Historical' && (!rangeFrom || !rangeTo)) {
      toast.error('Dla zakresu historycznego ustaw daty Od i Do.')
      return null
    }
    if (mode === 'Historical' && rangeFrom > rangeTo) {
      toast.error('Data Od nie może być późniejsza niż Do.')
      return null
    }
    return {
      mode,
      rangeFromUtc: mode === 'Historical' ? fromDateInputValue(rangeFrom) : null,
      rangeToUtc: mode === 'Historical' ? fromDateInputValue(rangeTo) : null,
      seed: seedValue != null && Number.isFinite(seedValue) ? seedValue : null,
      speedMultiplier: speedValue,
      maxShipmentsPerTick: maxValue,
    }
  }

  function startRun() {
    if (!canStart) return
    const payload = buildStartPayload()
    if (!payload) return
    startMutation.mutate(payload)
  }

  async function onToggle(next: boolean) {
    if (!canSimulate || busy) return
    if (!next) {
      if (isActive) stopMutation.mutate()
      return
    }
    startRun()
  }

  return (
    <div className="grid flex-1 gap-4">
      {!canSimulate ? (
        <Alert>
          <AlertTitle>Brak uprawnienia</AlertTitle>
          <AlertDescription>
            Symulator wymaga uprawnienia Shipments.Simulate (Supervisor / Administrator).
          </AlertDescription>
        </Alert>
      ) : null}

      <Card>
        <CardHeader className="flex flex-row items-start justify-between gap-4 space-y-0">
          <div className="space-y-1">
            <CardTitle className="flex items-center gap-2">
              <FlaskConical className="size-5" />
              Symulacja scenariuszy
            </CardTitle>
            <CardDescription>
              Po historii wróć do „Na żywo” i Start — czas wraca do realtime UTC. Po zakończeniu możesz
              też zmienić zakres/seed i odpalić kolejny przebieg.
            </CardDescription>
          </div>
          <div className="flex items-center gap-3">
            <span className="text-sm font-medium">{isActive ? 'ON' : 'OFF'}</span>
            <Switch
              checked={isActive}
              disabled={!canSimulate || busy || (!isActive && !canStart)}
              onCheckedChange={(checked) => void onToggle(checked)}
              aria-label="Włącz lub wyłącz symulację"
            />
          </div>
        </CardHeader>
        <CardContent className="grid gap-4">
          <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
            <div className="grid gap-2">
              <Label>Tryb</Label>
              <div className="flex gap-2">
                <Button
                  type="button"
                  size="sm"
                  variant={mode === 'Live' ? 'default' : 'outline'}
                  disabled={!canEditConfig}
                  onClick={selectLiveMode}
                >
                  Na żywo
                </Button>
                <Button
                  type="button"
                  size="sm"
                  variant={mode === 'Historical' ? 'default' : 'outline'}
                  disabled={!canEditConfig}
                  onClick={selectHistoricalMode}
                >
                  Zakres historyczny
                </Button>
              </div>
            </div>

            {mode === 'Historical' ? (
              <>
                <div className="grid gap-2">
                  <Label htmlFor="sim-from">Od</Label>
                  <Input
                    id="sim-from"
                    type="date"
                    value={rangeFrom}
                    disabled={!canEditConfig}
                    onChange={(e) => {
                      setRangeFrom(e.target.value)
                      setConfigDirty(true)
                    }}
                  />
                </div>
                <div className="grid gap-2">
                  <Label htmlFor="sim-to">Do</Label>
                  <Input
                    id="sim-to"
                    type="date"
                    value={rangeTo}
                    disabled={!canEditConfig}
                    onChange={(e) => {
                      setRangeTo(e.target.value)
                      setConfigDirty(true)
                    }}
                  />
                </div>
              </>
            ) : (
              <div className="text-muted-foreground grid gap-1 text-sm md:col-span-2">
                Realtime: bieżący czas UTC, bez zakresu historycznego. Po historii kliknij „Na żywo” i
                Start — wirtualny kalendarz wraca do teraz.
              </div>
            )}

            <div className="grid gap-2">
              <Label htmlFor="sim-seed">Seed</Label>
              <Input
                id="sim-seed"
                inputMode="numeric"
                placeholder="auto"
                value={seed}
                disabled={!canEditConfig}
                onChange={(e) => {
                  setSeed(e.target.value)
                  setConfigDirty(true)
                }}
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="sim-speed">Prędkość</Label>
              <Input
                id="sim-speed"
                type="number"
                min={0.25}
                max={64}
                step={0.25}
                value={speed}
                disabled={!canEditConfig}
                onChange={(e) => {
                  setSpeed(e.target.value)
                  setConfigDirty(true)
                }}
              />
            </div>
            <div className="grid gap-2">
              <Label htmlFor="sim-limit">Limit wysyłek / tick</Label>
              <Input
                id="sim-limit"
                type="number"
                min={1}
                max={500}
                value={maxPerTick}
                disabled={!canEditConfig}
                onChange={(e) => {
                  setMaxPerTick(e.target.value)
                  setConfigDirty(true)
                }}
              />
            </div>
          </div>

          {(status?.eligibleShipmentCount ?? 0) === 0 && !isActive ? (
            <Alert>
              <AlertTitle>Brak aktywnych wysyłek</AlertTitle>
              <AlertDescription>
                Symulator przesuwa tylko wysyłki w statusie Utworzono / Przekazana / W drodze (bez
                otwartego wyjątku). Po pełnym przebiegu utwórz nowe wysyłki na stanowisku, zanim
                uruchomisz kolejny zakres.
              </AlertDescription>
            </Alert>
          ) : null}

          <div className="flex flex-wrap gap-2">
            <Button type="button" disabled={!canStart} onClick={startRun}>
              <Play className="size-4" />
              {runStatus === 'Completed' || runStatus === 'Stopped' || runStatus === 'Failed'
                ? 'Uruchom ponownie'
                : 'Start'}
            </Button>
            <Button
              type="button"
              variant="outline"
              disabled={!canSimulate || !isRunning || busy}
              onClick={() => pauseMutation.mutate()}
            >
              <Pause className="size-4" />
              Pauza
            </Button>
            <Button
              type="button"
              variant="outline"
              disabled={!canSimulate || !isPaused || busy}
              onClick={() => resumeMutation.mutate()}
            >
              <Play className="size-4" />
              Wznów
            </Button>
            <Button
              type="button"
              variant="destructive"
              disabled={!canSimulate || !isActive || busy}
              onClick={() => stopMutation.mutate()}
            >
              <Square className="size-4" />
              Stop
            </Button>
            <Button asChild variant="ghost">
              <Link to="/work/shipping">Wróć do stanowiska</Link>
            </Button>
          </div>
        </CardContent>
      </Card>

      <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_minmax(0,1.2fr)]">
        <Card>
          <CardHeader>
            <CardTitle>Postęp</CardTitle>
            <CardDescription>Stan runu i rozkład scenariuszy</CardDescription>
          </CardHeader>
          <CardContent className="grid gap-3 text-sm">
            {statusQuery.isLoading ? <p className="text-muted-foreground">Ładowanie…</p> : null}
            {statusQuery.isError ? (
              <Alert variant="destructive">
                <AlertTitle>Błąd statusu</AlertTitle>
                <AlertDescription>
                  {statusQuery.error instanceof Error
                    ? statusQuery.error.message
                    : 'Nie udało się pobrać statusu.'}
                </AlertDescription>
              </Alert>
            ) : null}
            {status ? (
              <>
                <div className="flex flex-wrap items-center gap-2">
                  <Badge variant="secondary">{statusLabel(String(runStatus))}</Badge>
                  <Badge variant="outline">
                    {status.mode === 'Historical' ? 'Historyczny' : 'Na żywo'}
                  </Badge>
                  <Badge variant="outline">
                    Kolejka: {status.eligibleShipmentCount} aktywnych
                  </Badge>
                </div>
                <dl className="grid grid-cols-2 gap-x-3 gap-y-2">
                  <div>
                    <dt className="text-muted-foreground">Tura</dt>
                    <dd className="font-medium tabular-nums">{status.turnNumber}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground">Kroki</dt>
                    <dd className="font-medium tabular-nums">{status.stepsCompleted}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground">Czas wirtualny</dt>
                    <dd className="font-medium">
                      {status.currentVirtualDateUtc
                        ? new Date(status.currentVirtualDateUtc).toLocaleString('pl-PL')
                        : '—'}
                    </dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground">Seed</dt>
                    <dd className="font-medium tabular-nums">{status.seed}</dd>
                  </div>
                </dl>
                {scenarioBreakdown ? (
                  <div className="grid grid-cols-3 gap-2">
                    {scenarioBreakdown.map((item) => (
                      <div
                        key={item.label}
                        className={cn(
                          'rounded-md border px-3 py-2',
                          item.tone === 'ok' && 'border-[var(--pf-signal)]/30',
                          item.tone === 'bad' && 'border-destructive/30',
                          item.tone === 'warn' && 'border-[var(--pf-warn)]/40',
                        )}
                      >
                        <p className="text-muted-foreground text-xs">{item.label}</p>
                        <p className="text-lg font-semibold tabular-nums">{item.value}</p>
                      </div>
                    ))}
                  </div>
                ) : null}
                {status.lastError ? (
                  <Alert variant="destructive">
                    <AlertTitle>Ostatni błąd</AlertTitle>
                    <AlertDescription>{status.lastError}</AlertDescription>
                  </Alert>
                ) : null}
              </>
            ) : null}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Dziennik decyzji</CardTitle>
            <CardDescription>Ostatnie kroki tury (odtwarzalne z seed + turn)</CardDescription>
          </CardHeader>
          <CardContent className="max-h-[28rem] overflow-y-auto px-0 pt-0">
            {(status?.recentDecisions.length ?? 0) === 0 ? (
              <p className="text-muted-foreground px-6 py-4 text-sm">Brak kroków — uruchom symulację.</p>
            ) : (
              <ul className="divide-y">
                {status!.recentDecisions.map((log) => (
                  <li key={log.id} className="grid gap-1 px-6 py-3 text-sm">
                    <div className="flex flex-wrap items-center gap-2">
                      <span className="font-medium tabular-nums">Tura {log.turnNumber}</span>
                      <Badge variant="outline">{log.action}</Badge>
                      {log.scenario ? <Badge variant="secondary">{log.scenario}</Badge> : null}
                    </div>
                    <div className="text-muted-foreground flex flex-wrap gap-x-3 gap-y-1">
                      <EntityLink kind="shipments" id={log.shipmentId}>
                        {log.trackingNumber}
                      </EntityLink>
                      <span>
                        {statusLabel(log.statusBefore)} → {statusLabel(log.statusAfter)}
                      </span>
                      <span>{new Date(log.virtualTimeUtc).toLocaleString('pl-PL')}</span>
                      {log.exceptionCaseId ? (
                        <EntityLink kind="exceptions" id={log.exceptionCaseId}>
                          Incydent
                        </EntityLink>
                      ) : null}
                    </div>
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
