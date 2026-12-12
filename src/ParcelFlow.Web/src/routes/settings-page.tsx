import { useEffect, useState } from 'react'
import { PageHeader } from '@/components/PageHeader'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Label } from '@/components/ui/label'
import { Switch } from '@/components/ui/switch'
import { useSession } from '@/features/session/SessionProvider'
import {
  applyPreferences,
  loadPreferences,
  savePreferences,
  type AppPreferences,
  type ThemePreference,
  type UiDensity,
} from '@/lib/preferences'
import { APP_NAME, APP_VERSION } from '@/lib/version'
import { toast } from 'sonner'
import { cn } from '@/lib/utils'

const themes: { id: ThemePreference; label: string; hint: string }[] = [
  { id: 'system', label: 'Systemowy', hint: 'Jak w systemie' },
  { id: 'light', label: 'Jasny', hint: 'Dzień na hali' },
  { id: 'dark', label: 'Ciemny', hint: 'Mniej blasku' },
]

const densities: { id: UiDensity; label: string; hint: string }[] = [
  { id: 'comfortable', label: 'Wygodny', hint: 'Więcej odstępów' },
  { id: 'compact', label: 'Zwarty', hint: 'Więcej wierszy' },
]

export function SettingsPage() {
  const [prefs, setPrefs] = useState<AppPreferences>(() => loadPreferences())
  const {
    session,
    demoPersonas,
    personaKey,
    switchPersona,
    canImpersonate,
    startImpersonation,
    stopImpersonation,
  } = useSession()
  const isDemoAuth = session?.authMode === 'development-demo' || import.meta.env.DEV
  // Soft login switch must stay available for every demo persona (otherwise you get stuck
  // as supervisor/packer with no way back). Impersonation remains admin-only.
  const canSwitchDemoPersona = isDemoAuth && !session?.isImpersonating

  useEffect(() => {
    applyPreferences(prefs)
  }, [prefs])

  function update(next: Partial<AppPreferences>) {
    const merged = { ...prefs, ...next }
    setPrefs(merged)
    savePreferences(merged)
    toast.success('Zapisano preferencje')
  }

  return (
    <div className="mx-auto grid w-full max-w-3xl gap-6">
      <PageHeader
        title="Ustawienia"
        description="Dostosuj wygląd i zachowanie aplikacji na tym urządzeniu."
      />

      {canSwitchDemoPersona ? (
        <Card>
          <CardHeader>
            <CardTitle>Użytkownicy demo (Development)</CardTitle>
            <CardDescription>
              Soft login - „Zaloguj” zmienia personę (
              <code className="text-xs">X-ParcelFlow-Demo-Persona</code>). Dostępne dla każdej
              persony demo, żeby dało się wrócić np. z kierownika zmiany. Uprawnienia egzekwuje
              API.
            </CardDescription>
          </CardHeader>
          <CardContent className="grid gap-2">
            {demoPersonas.map((persona) => (
              <button
                key={persona.key}
                type="button"
                onClick={() => switchPersona(persona.key)}
                className={cn(
                  'hover:bg-muted/60 rounded-xl border px-3 py-3 text-left transition-colors',
                  personaKey === persona.key && !session?.isImpersonating && 'border-primary bg-accent/40',
                )}
              >
                <p className="text-sm font-medium">
                  {persona.displayName}
                  <span className="text-muted-foreground font-normal"> · {persona.jobTitle}</span>
                </p>
                <p className="text-muted-foreground text-xs">
                  Role: {persona.roles.join(', ')} · Zaloguj jako ta persona
                </p>
              </button>
            ))}
          </CardContent>
        </Card>
      ) : isDemoAuth && session?.isImpersonating ? (
        <Card>
          <CardHeader>
            <CardTitle>Sesja demo</CardTitle>
            <CardDescription>
              {session.displayName ?? 'Operator'} · {session.jobTitle ?? '-'} - zakończ
              impersonację, żeby przełączyć personę soft loginem.
            </CardDescription>
          </CardHeader>
        </Card>
      ) : null}

      {canImpersonate || session?.isImpersonating ? (
        <Card>
          <CardHeader>
            <CardTitle>Impersonacja (admin)</CardTitle>
            <CardDescription>
              Tylko z uprawnieniem <code className="text-xs">Users.Manage</code>. Pozostajesz
              administratorem w nagłówku persony; API stosuje uprawnienia celu. Nagłówek{' '}
              <code className="text-xs">X-ParcelFlow-Impersonate</code>.
            </CardDescription>
          </CardHeader>
          <CardContent className="grid gap-2">
            {session?.isImpersonating ? (
              <div className="bg-amber-50 dark:bg-amber-950/40 flex flex-wrap items-center justify-between gap-2 rounded-xl border border-amber-600/40 px-3 py-3">
                <p className="text-sm">
                  Aktywna impersonacja: <strong>{session.displayName}</strong>
                  {session.impersonatorDisplayName
                    ? ` (admin: ${session.impersonatorDisplayName})`
                    : ''}
                </p>
                <button
                  type="button"
                  className="text-sm font-medium underline"
                  onClick={() => stopImpersonation()}
                >
                  Zakończ
                </button>
              </div>
            ) : null}
            {canImpersonate
              ? demoPersonas
                  .filter((p) => p.key !== personaKey)
                  .map((persona) => (
                    <button
                      key={`imp-${persona.key}`}
                      type="button"
                      onClick={() => startImpersonation(persona.key)}
                      className="hover:bg-muted/60 rounded-xl border px-3 py-3 text-left transition-colors"
                    >
                      <p className="text-sm font-medium">
                        Impersonuj: {persona.displayName}
                        <span className="text-muted-foreground font-normal">
                          {' '}
                          · {persona.jobTitle}
                        </span>
                      </p>
                      <p className="text-muted-foreground text-xs">
                        Role celu: {persona.roles.join(', ')}
                      </p>
                    </button>
                  ))
              : null}
          </CardContent>
        </Card>
      ) : null}

      <Card>
        <CardHeader>
          <CardTitle>Wygląd</CardTitle>
          <CardDescription>Motyw i gęstość list - tylko lokalnie w przeglądarce.</CardDescription>
        </CardHeader>
        <CardContent className="grid gap-6">
          <div className="grid gap-2">
            <Label>Motyw</Label>
            <div className="grid gap-2 sm:grid-cols-3">
              {themes.map((theme) => (
                <button
                  key={theme.id}
                  type="button"
                  onClick={() => update({ theme: theme.id })}
                  className={cn(
                    'hover:bg-muted/60 rounded-xl border px-3 py-3 text-left transition-colors',
                    prefs.theme === theme.id && 'border-primary bg-accent/40',
                  )}
                >
                  <p className="text-sm font-medium">{theme.label}</p>
                  <p className="text-muted-foreground text-xs">{theme.hint}</p>
                </button>
              ))}
            </div>
          </div>

          <div className="grid gap-2">
            <Label>Gęstość UI</Label>
            <div className="grid gap-2 sm:grid-cols-2">
              {densities.map((density) => (
                <button
                  key={density.id}
                  type="button"
                  onClick={() => update({ density: density.id })}
                  className={cn(
                    'hover:bg-muted/60 rounded-xl border px-3 py-3 text-left transition-colors',
                    prefs.density === density.id && 'border-primary bg-accent/40',
                  )}
                >
                  <p className="text-sm font-medium">{density.label}</p>
                  <p className="text-muted-foreground text-xs">{density.hint}</p>
                </button>
              ))}
            </div>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Błędy i wsparcie</CardTitle>
          <CardDescription>
            Czy pokazywać techniczne kody błędów operatorowi (np. order.number_conflict).
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex items-center justify-between gap-4 rounded-xl border px-3 py-3">
            <div>
              <Label htmlFor="showErrorCodes">Kody błędów w komunikatach</Label>
              <p className="text-muted-foreground text-xs">
                Wyłączone = czytelny komunikat; włączone = też kod dla IT.
              </p>
            </div>
            <Switch
              id="showErrorCodes"
              checked={prefs.showErrorCodes}
              onCheckedChange={(showErrorCodes) => update({ showErrorCodes })}
            />
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>O aplikacji</CardTitle>
          <CardDescription>
            {APP_NAME} · wersja {APP_VERSION}
          </CardDescription>
        </CardHeader>
        <CardContent className="text-muted-foreground text-sm">
          Preferencje zapisują się tylko na tym urządzeniu. Nie synchronizują się między
          stanowiskami.
        </CardContent>
      </Card>
    </div>
  )
}
