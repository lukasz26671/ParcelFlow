import { StrictMode, useEffect } from 'react'
import { createRoot } from 'react-dom/client'
import { QueryClientProvider } from '@tanstack/react-query'
import { ErrorBoundary } from 'react-error-boundary'
import { AppErrorFallback } from '@/components/AppErrorFallback'
import { SessionRouterProvider } from '@/components/SessionRouterProvider'
import { TooltipProvider } from '@/components/ui/tooltip'
import { Toaster } from '@/components/ui/sonner'
import {
  ErrorPresenterProvider,
  useErrorPresenter,
} from '@/features/errors/ErrorPresenterProvider'
import { OperationsHubProvider } from '@/features/realtime/operations-hub'
import { SessionProvider } from '@/features/session/SessionProvider'
import { installHybridSpaGuards } from '@/lib/hybrid-webview'
import { createAppQueryClient, setQueryErrorDiagnosticsHandler } from '@/lib/queryClient'
import './index.css'

installHybridSpaGuards()

const queryClient = createAppQueryClient()

function QueryDiagnosticsBridge({ children }: { children: React.ReactNode }) {
  const { openDiagnostics } = useErrorPresenter()

  useEffect(() => {
    setQueryErrorDiagnosticsHandler((error) => openDiagnostics(error.problem))
    return () => setQueryErrorDiagnosticsHandler(undefined)
  }, [openDiagnostics])

  return children
}

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <ErrorBoundary FallbackComponent={AppErrorFallback}>
      <QueryClientProvider client={queryClient}>
        <ErrorPresenterProvider>
          <QueryDiagnosticsBridge>
            <TooltipProvider>
              <SessionProvider>
                <OperationsHubProvider>
                  <SessionRouterProvider />
                  <Toaster richColors closeButton position="bottom-center" />
                </OperationsHubProvider>
              </SessionProvider>
            </TooltipProvider>
          </QueryDiagnosticsBridge>
        </ErrorPresenterProvider>
      </QueryClientProvider>
    </ErrorBoundary>
  </StrictMode>,
)
