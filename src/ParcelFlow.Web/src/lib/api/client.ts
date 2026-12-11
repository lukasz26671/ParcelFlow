import { demoPersonaHeaders } from '@/lib/demo-persona'
import { ApiNetworkError, ApiProblemError } from './errors'
import { parseProblemDetails, readErrorPayload } from './parseProblemDetails'
import type { ApiRequestOptions } from './types'

export const API_V1_PREFIX = '/api/v1'

function getApiBaseUrl(): string {
  const configured = import.meta.env.VITE_API_BASE_URL
  if (typeof configured === 'string' && configured.trim().length > 0) {
    return configured.replace(/\/$/, '')
  }

  throw new Error(
    'Brak VITE_API_BASE_URL. Ustaw adres API w pliku .env (zobacz .env.example).',
  )
}

/** Rewrites legacy `/api/...` paths to the versioned `/api/v1/...` contract. */
export function resolveApiPath(path: string): string {
  const normalized = path.startsWith('/') ? path : `/${path}`
  if (normalized.startsWith('/api/v')) {
    return normalized
  }
  if (normalized.startsWith('/api/')) {
    return `${API_V1_PREFIX}/${normalized.slice('/api/'.length)}`
  }
  return normalized
}

export async function apiFetch<T>(
  path: string,
  options: ApiRequestOptions = {},
): Promise<T> {
  const { suppressGlobalError: _suppress, ...init } = options
  const url = `${getApiBaseUrl()}${resolveApiPath(path)}`

  let response: Response
  try {
    response = await fetch(url, {
      ...init,
      headers: {
        Accept: 'application/json, application/problem+json',
        ...(init.body ? { 'Content-Type': 'application/json' } : {}),
        ...demoPersonaHeaders(),
        ...init.headers,
      },
    })
  } catch {
    throw new ApiNetworkError()
  }

  if (response.ok) {
    if (response.status === 204) {
      return undefined as T
    }

    const text = await response.text()
    if (!text.trim()) {
      return undefined as T
    }

    try {
      return JSON.parse(text) as T
    } catch {
      return text as T
    }
  }

  const payload = await readErrorPayload(response)
  const problem = parseProblemDetails(payload, response.status)
  throw new ApiProblemError(problem, response.status)
}

export function getApiBaseUrlForDisplay(): string {
  try {
    return getApiBaseUrl()
  } catch {
    return '(nie skonfigurowano)'
  }
}
