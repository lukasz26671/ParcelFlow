import { apiFetch } from '@/lib/api/client'

export type HealthStatus = {
  status: string
  raw: string
}

export async function fetchHealth(): Promise<HealthStatus> {
  const raw = await apiFetch<string | Record<string, unknown>>('/health')
  if (typeof raw === 'string') {
    return { status: raw, raw }
  }

  const status =
    typeof raw === 'object' && raw && 'status' in raw && typeof raw.status === 'string'
      ? raw.status
      : 'Unknown'

  return {
    status,
    raw: JSON.stringify(raw),
  }
}
