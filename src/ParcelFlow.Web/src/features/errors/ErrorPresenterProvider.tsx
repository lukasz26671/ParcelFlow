import { createContext, useCallback, useContext, useMemo, useState, type ReactNode } from 'react'
import type { ApiProblemError } from '@/lib/api/errors'
import type { ApiProblemDetails } from '@/lib/api/types'
import { ErrorDiagnosticsDialog } from './ErrorDiagnosticsDialog'
import { presentError } from './presentError'

type ErrorPresenterContextValue = {
  openDiagnostics: (problem: ApiProblemDetails) => void
  present: (error: unknown, suppressGlobalError?: boolean) => void
}

const ErrorPresenterContext = createContext<ErrorPresenterContextValue | null>(null)

export function ErrorPresenterProvider({ children }: { children: ReactNode }) {
  const [problem, setProblem] = useState<ApiProblemDetails | null>(null)
  const [open, setOpen] = useState(false)

  const openDiagnostics = useCallback((next: ApiProblemDetails) => {
    setProblem(next)
    setOpen(true)
  }, [])

  const present = useCallback(
    (error: unknown, suppressGlobalError?: boolean) => {
      presentError(error, {
        suppressGlobalError,
        onDiagnostics: (apiError: ApiProblemError) => openDiagnostics(apiError.problem),
      })
    },
    [openDiagnostics],
  )

  const value = useMemo(
    () => ({
      openDiagnostics,
      present,
    }),
    [openDiagnostics, present],
  )

  return (
    <ErrorPresenterContext.Provider value={value}>
      {children}
      <ErrorDiagnosticsDialog open={open} onOpenChange={setOpen} problem={problem} />
    </ErrorPresenterContext.Provider>
  )
}

export function useErrorPresenter(): ErrorPresenterContextValue {
  const context = useContext(ErrorPresenterContext)
  if (!context) {
    throw new Error('useErrorPresenter musi być używane wewnątrz ErrorPresenterProvider.')
  }

  return context
}
