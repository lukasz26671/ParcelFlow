import type { ApiProblemDetails } from './types'

function asString(value: unknown): string | undefined {
  return typeof value === 'string' && value.length > 0 ? value : undefined
}

function asNumber(value: unknown): number | undefined {
  return typeof value === 'number' && Number.isFinite(value) ? value : undefined
}

function asErrors(value: unknown): Record<string, string[]> | undefined {
  if (!value || typeof value !== 'object' || Array.isArray(value)) {
    return undefined
  }

  const result: Record<string, string[]> = {}
  for (const [key, messages] of Object.entries(value)) {
    if (!Array.isArray(messages)) {
      continue
    }
    const cleaned = messages.filter((message): message is string => typeof message === 'string')
    if (cleaned.length > 0) {
      result[key] = cleaned
    }
  }

  return Object.keys(result).length > 0 ? result : undefined
}

export function parseProblemDetails(
  payload: unknown,
  fallbackStatus: number,
): ApiProblemDetails {
  if (!payload || typeof payload !== 'object' || Array.isArray(payload)) {
    return {
      status: fallbackStatus,
      title: 'Nieoczekiwana odpowiedź',
      detail: 'Serwer zwrócił odpowiedź, której nie można zinterpretować jako Problem Details.',
      code: `http.${fallbackStatus}`,
    }
  }

  const record = payload as Record<string, unknown>
  return {
    type: asString(record.type),
    title: asString(record.title) ?? 'Operacja nie powiodła się',
    status: asNumber(record.status) ?? fallbackStatus,
    detail: asString(record.detail),
    instance: asString(record.instance),
    code: asString(record.code),
    traceId: asString(record.traceId),
    errors: asErrors(record.errors),
  }
}

export async function readErrorPayload(response: Response): Promise<unknown> {
  const raw = await response.text()
  if (!raw.trim()) {
    return null
  }

  try {
    return JSON.parse(raw) as unknown
  } catch {
    return { detail: raw.slice(0, 200) }
  }
}
