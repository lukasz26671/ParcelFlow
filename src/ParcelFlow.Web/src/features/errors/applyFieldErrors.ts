import type { FieldValues, Path, UseFormSetError } from 'react-hook-form'
import type { ApiProblemDetails } from '@/lib/api/types'

/** Maps FluentValidation paths like `Items[0].Quantity` to RHF `items.0.quantity`. */
export function toFormFieldPath(serverField: string): string {
  return serverField
    .replace(/\[(\d+)\]/g, '.$1')
    .split('.')
    .filter(Boolean)
    .map((segment) =>
      /^\d+$/.test(segment)
        ? segment
        : segment.charAt(0).toLowerCase() + segment.slice(1),
    )
    .join('.')
}

export function applyProblemFieldErrors<TFieldValues extends FieldValues>(
  setError: UseFormSetError<TFieldValues>,
  problem: ApiProblemDetails,
): boolean {
  if (!problem.errors) {
    return false
  }

  let applied = false
  for (const [field, messages] of Object.entries(problem.errors)) {
    const message = messages[0]
    if (!message) {
      continue
    }

    setError(toFormFieldPath(field) as Path<TFieldValues>, {
      type: 'server',
      message,
    })
    applied = true
  }

  return applied
}
