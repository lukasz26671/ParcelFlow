import { AlertTriangle } from 'lucide-react'
import type { FallbackProps } from 'react-error-boundary'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'

export function AppErrorFallback({ error, resetErrorBoundary }: FallbackProps) {
  return (
    <div className="flex min-h-svh items-center justify-center p-6">
      <Card className="max-w-lg">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <AlertTriangle className="size-5 text-destructive" />
            Awaria interfejsu
          </CardTitle>
          <CardDescription>
            Wystąpił nieoczekiwany błąd renderowania. Możesz spróbować odzyskać widok bez
            ujawniania szczegółów technicznych serwera.
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <p className="text-muted-foreground text-sm">
            {error instanceof Error ? error.message : 'Nieznany błąd renderowania.'}
          </p>
          <Button type="button" onClick={resetErrorBoundary}>
            Spróbuj ponownie
          </Button>
        </CardContent>
      </Card>
    </div>
  )
}
