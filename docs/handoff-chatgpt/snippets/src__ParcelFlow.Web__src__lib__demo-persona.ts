const PERSONA_KEY = 'parcelflow.demo-persona.v1'
const IMPERSONATE_KEY = 'parcelflow.demo-impersonate.v1'
const PERSONA_HEADER = 'X-ParcelFlow-Demo-Persona'
const IMPERSONATE_HEADER = 'X-ParcelFlow-Impersonate'

export const DEMO_PERSONA_HEADER = PERSONA_HEADER
export const DEMO_IMPERSONATE_HEADER = IMPERSONATE_HEADER

/** Local Development preference only — never a source of truth for permissions. */
export function loadDemoPersonaKey(): string {
  try {
    return localStorage.getItem(PERSONA_KEY)?.trim() || 'admin'
  } catch {
    return 'admin'
  }
}

export function saveDemoPersonaKey(key: string) {
  localStorage.setItem(PERSONA_KEY, key)
}

export function loadImpersonationKey(): string | null {
  try {
    const value = localStorage.getItem(IMPERSONATE_KEY)?.trim()
    return value || null
  } catch {
    return null
  }
}

export function saveImpersonationKey(key: string | null) {
  if (!key) {
    localStorage.removeItem(IMPERSONATE_KEY)
    return
  }
  localStorage.setItem(IMPERSONATE_KEY, key)
}

export function demoPersonaHeaders(): Record<string, string> {
  const key = loadDemoPersonaKey()
  const headers: Record<string, string> = {}
  if (!key || key === 'anonymous') {
    headers[PERSONA_HEADER] = 'anonymous'
    return headers
  }
  headers[PERSONA_HEADER] = key
  const impersonate = loadImpersonationKey()
  if (impersonate && impersonate !== key) {
    headers[IMPERSONATE_HEADER] = impersonate
  }
  return headers
}

/** SignalR WebSockets cannot send custom headers — use accessTokenFactory with this value. */
export function demoSignalRAccessToken(): string {
  const key = loadDemoPersonaKey() || 'admin'
  if (key === 'anonymous') return 'anonymous'
  const impersonate = loadImpersonationKey()
  if (impersonate && impersonate !== key) return `${key}|${impersonate}`
  return key
}
