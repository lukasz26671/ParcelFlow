import { useMemo } from 'react'
import { Combobox as ComboboxPrimitive } from '@base-ui/react'
import {
  Combobox,
  ComboboxContent,
  ComboboxEmpty,
  ComboboxInput,
  ComboboxItem,
  ComboboxList,
} from '@/components/ui/combobox'
import { cn } from '@/lib/utils'

export type LookupOption = {
  value: string
  label: string
}

type LookupComboboxProps = {
  id?: string
  value: string
  onChange: (value: string) => void
  onBlur?: () => void
  options: LookupOption[]
  placeholder?: string
  emptyText?: string
  disabled?: boolean
  invalid?: boolean
  className?: string
}

export function LookupCombobox({
  id,
  value,
  onChange,
  onBlur,
  options,
  placeholder = 'Wyszukaj…',
  emptyText = 'Brak wyników.',
  disabled = false,
  invalid = false,
  className,
}: LookupComboboxProps) {
  const items = useMemo(
    () =>
      ComboboxPrimitive.createItems(options, {
        getValue: (option) => option.value,
        getLabel: (option) => option.label,
      }),
    [options],
  )

  return (
    <Combobox
      items={items}
      value={value || null}
      onValueChange={(next) => onChange(typeof next === 'string' ? next : '')}
      disabled={disabled}
    >
      <ComboboxInput
        id={id}
        placeholder={placeholder}
        showClear={!!value}
        disabled={disabled}
        aria-invalid={invalid || undefined}
        className={cn('w-full', className)}
        onBlur={onBlur}
      />
      <ComboboxContent className="w-(--anchor-width)">
        <ComboboxEmpty>{emptyText}</ComboboxEmpty>
        <ComboboxList>
          {(option: LookupOption) => (
            <ComboboxItem key={option.value} value={option.value}>
              {option.label}
            </ComboboxItem>
          )}
        </ComboboxList>
      </ComboboxContent>
    </Combobox>
  )
}
