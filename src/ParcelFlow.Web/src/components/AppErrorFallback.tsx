import { AlertTriangle, RotateCcw } from 'lucide-react'
import type { FallbackProps } from 'react-error-boundary'
import { ErrorPageTemplate } from '@/components/ErrorPageTemplate'
import { Button } from '@/components/ui/button'

type AppErrorFallbackProps = {
  error: unknown
  resetErrorBoundary?: () => void
  /** Passed by TanStack Router's defaultErrorComponent. */
  reset?: () => void
  fullScreen?: boolean
}

export function AppErrorFallback({
  error,
  resetErrorBoundary,
  reset,
  fullScreen = true,
}: AppErrorFallbackProps) {
  const handleReset = resetErrorBoundary ?? reset

  return (
    <ErrorPageTemplate
      fullScreen={fullScreen}
      tone="destructive"
      code="Błąd aplikacji"
      icon={<AlertTriangle />}
      title="Nie udało się wyświetlić widoku"
      description={
        <p>
          Wystąpił nieoczekiwany błąd podczas renderowania tej części aplikacji. Zapisane dane są
          bezpieczne — spróbuj odświeżyć widok lub wróć na stronę główną.
        </p>
      }
      actions={
        <>
          {handleReset ? (
            <Button type="button" size="lg" onClick={handleReset}>
              <RotateCcw className="size-4" />
              Spróbuj ponownie
            </Button>
          ) : null}
          <Button
            type="button"
            variant="outline"
            size="lg"
            onClick={() => window.location.assign('/')}
          >
            Wróć na stronę główną
          </Button>
        </>
      }
    >
      <details className="text-muted-foreground w-full max-w-lg text-left text-xs">
        <summary className="cursor-pointer text-center">Szczegóły techniczne</summary>
        <pre className="bg-muted mt-2 max-h-48 overflow-auto rounded-lg p-3 whitespace-pre-wrap">
          {error instanceof Error ? error.message : 'Nieznany błąd renderowania.'}
        </pre>
      </details>
    </ErrorPageTemplate>
  )
}

export function RootErrorFallback(props: FallbackProps) {
  return <AppErrorFallback {...props} fullScreen />
}

export function RouteErrorFallback({ error, reset }: { error: unknown; reset: () => void }) {
  return <AppErrorFallback error={error} reset={reset} fullScreen={false} />
}
