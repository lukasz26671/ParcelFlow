import { apiFetch } from '@/lib/api/client'
import type { DemoPersonaOption, Session } from './types'

export function fetchSession() {
  return apiFetch<Session>('/api/session')
}

export function fetchDemoPersonas() {
  return apiFetch<DemoPersonaOption[]>('/api/session/demo-personas')
}
