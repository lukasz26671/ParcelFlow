import { useState } from 'react'
import { Link } from '@tanstack/react-router'
import { useMutation, useQuery } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { PageHeader } from '@/components/PageHeader'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { InlineStatusSkeleton } from '@/components/skeletons'
import { fetchDiagnosticProblem, type DiagnosticKind } from '@/features/diagnostics/api'
import { applyProblemFieldErrors } from '@/features/errors/applyFieldErrors'
import { useErrorPresenter } from '@/features/errors/ErrorPresenterProvider'
import { fetchHealth } from '@/features/health/api'
import { isApiProblemError, isValidationProblem } from '@/lib/api/errors'
import { getApiBaseUrlForDisplay } from '@/lib/api/client'
import { APP_NAME, APP_VERSION } from '@/lib/version'

const demoSchema = z.object({
  name: z.string().min(1, 'Nazwa jest wymagana.'),
})

type DemoFormValues = z.infer<typeof demoSchema>

export function SystemPage() {
  const { openDiagnostics } = useErrorPresenter()
  const [devOpen, setDevOpen] = useState(false)
  const [crashPreview, setCrashPreview] = useState(false)

  // Podgląd strony awarii: błąd rzucony w renderze trafia do AppErrorFallback.
  if (crashPreview) {
    throw new Error('Symulowana awaria interfejsu (narzędzia deweloperskie).')
  }
  const healthQuery = useQuery({
    queryKey: ['health'],
    queryFn: fetchHealth,
    refetchInterval: 30_000,
  })

  const form = useForm<DemoFormValues>({
    resolver: zodResolver(demoSchema),
    defaultValues: { name: '' },
  })

  const problemMutation = useMutation({
    mutationFn: (kind: DiagnosticKind) => fetchDiagnosticProblem(kind),
  })

  const validationMutation = useMutation({
    mutationFn: () => fetchDiagnosticProblem('validation'),
    meta: { suppressGlobalError: true },
    onError: (error) => {
      if (isValidationProblem(error)) {
        applyProblemFieldErrors(form.setError, error.problem)
        return
      }
      if (isApiProblemError(error)) openDiagnostics(error.problem)
    },
  })

  const conflictMutation = useMutation({
    mutationFn: () => fetchDiagnosticProblem('conflict'),
    meta: { suppressGlobalError: true },
  })

  return (
    <div className="mx-auto grid w-full max-w-3xl gap-6">
      <PageHeader
        title="System"
        description="Stan połączenia z API i informacje o wersji."
      />

      <div className="grid gap-4 sm:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>API</CardTitle>
            <CardDescription>Health check co 30 s</CardDescription>
          </CardHeader>
          <CardContent className="text-sm">
            {healthQuery.isLoading ? <InlineStatusSkeleton /> : null}
            {healthQuery.isSuccess ? (
              <p className="flex items-center gap-2 font-medium">
                <span className="pf-status-dot bg-[var(--pf-signal)]" />
                Działa
              </p>
            ) : null}
            {healthQuery.isError ? (
              <p className="text-destructive flex items-center gap-2 font-medium">
                <span className="pf-status-dot bg-destructive" />
                Niedostępne
              </p>
            ) : null}
            <p className="text-muted-foreground mt-3 break-all font-mono text-xs">
              {getApiBaseUrlForDisplay()}
            </p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Aplikacja</CardTitle>
            <CardDescription>Wersja klienta</CardDescription>
          </CardHeader>
          <CardContent className="text-sm">
            <p className="font-medium">
              {APP_NAME} {APP_VERSION}
            </p>
            <p className="text-muted-foreground mt-2 text-xs">
              {typeof window === 'undefined' ? '-' : window.location.origin}
            </p>
          </CardContent>
        </Card>
      </div>

      <Card>
        <CardHeader className="flex-row items-center justify-between gap-3 space-y-0">
          <div>
            <CardTitle>Narzędzia deweloperskie</CardTitle>
            <CardDescription>
              Symulacja błędów API - tylko do testów w Development.
            </CardDescription>
          </div>
          <Button type="button" variant="outline" size="sm" onClick={() => setDevOpen((v) => !v)}>
            {devOpen ? 'Ukryj' : 'Pokaż'}
          </Button>
        </CardHeader>
        {devOpen ? (
          <CardContent className="grid gap-4">
            <div className="flex flex-wrap gap-2">
              <Button
                type="button"
                variant="outline"
                size="sm"
                onClick={() => problemMutation.mutate('not-found')}
              >
                Symuluj API 404
              </Button>
              <Button
                type="button"
                variant="outline"
                size="sm"
                onClick={() => problemMutation.mutate('exception')}
              >
                Symuluj API 500
              </Button>
              <Button type="button" variant="outline" size="sm" onClick={() => conflictMutation.mutate()}>
                Symuluj API 409
              </Button>
            </div>
            <div className="grid gap-2">
              <p className="text-muted-foreground text-xs">Podgląd stron błędów interfejsu</p>
              <div className="flex flex-wrap gap-2">
                <Button asChild variant="outline" size="sm">
                  <Link to="/$" params={{ _splat: 'nieistniejaca-strona' }}>
                    Strona 404
                  </Link>
                </Button>
                <Button asChild variant="outline" size="sm">
                  <Link to="/access-denied">Strona 403</Link>
                </Button>
                <Button type="button" variant="outline" size="sm" onClick={() => setCrashPreview(true)}>
                  Awaria interfejsu
                </Button>
              </div>
            </div>
            {conflictMutation.isError && isApiProblemError(conflictMutation.error) ? (
              <Alert>
                <AlertTitle>Konflikt stanu</AlertTitle>
                <AlertDescription className="space-y-2">
                  <p>{conflictMutation.error.problem.detail}</p>
                  <Button
                    type="button"
                    size="sm"
                    variant="secondary"
                    onClick={() => {
                      if (isApiProblemError(conflictMutation.error)) {
                        openDiagnostics(conflictMutation.error.problem)
                      }
                    }}
                  >
                    Szczegóły
                  </Button>
                </AlertDescription>
              </Alert>
            ) : null}
            <form
              className="grid max-w-md gap-3"
              onSubmit={form.handleSubmit(() => validationMutation.mutate())}
            >
              <div className="grid gap-2">
                <Label htmlFor="name">Test walidacji 422</Label>
                <Input id="name" {...form.register('name')} />
                {form.formState.errors.name ? (
                  <p className="text-destructive text-xs">{form.formState.errors.name.message}</p>
                ) : null}
              </div>
              <Button type="submit" size="sm" className="w-fit">
                Wyślij
              </Button>
            </form>
          </CardContent>
        ) : null}
      </Card>
    </div>
  )
}
