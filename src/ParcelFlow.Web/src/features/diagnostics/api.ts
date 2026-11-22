import { apiFetch } from '@/lib/api/client'

export type DiagnosticKind = 'not-found' | 'conflict' | 'validation' | 'exception'

export async function fetchDiagnosticProblem(kind: DiagnosticKind): Promise<never> {
  return apiFetch(`/api/diagnostics/problems/${kind}`)
}
