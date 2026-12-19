import { useMemo } from 'react'
import { Combobox as ComboboxPrimitive } from '@base-ui/react'
import {
  Combobox,
  ComboboxChip,
  ComboboxChips,
  ComboboxChipsInput,
  ComboboxContent,
  ComboboxEmpty,
  ComboboxItem,
  ComboboxList,
  useComboboxAnchor,
} from '@/components/ui/combobox'
import { cn } from '@/lib/utils'

export type MultiSelectOption = {
  value: string
  label: string
}

type MultiSelectComboboxProps = {
  id?: string
  value: string[]
  onChange: (value: string[]) => void
  onBlur?: () => void
  options: MultiSelectOption[]
  placeholder?: string
  emptyText?: string
  disabled?: boolean
  invalid?: boolean
  maxSelected?: number
  className?: string
}

export function MultiSelectCombobox({
  id,
  value,
  onChange,
  onBlur,
  options,
  placeholder = 'Wyszukaj…',
  emptyText = 'Brak wyników.',
  disabled = false,
  invalid = false,
  maxSelected,
  className,
}: MultiSelectComboboxProps) {
  const anchor = useComboboxAnchor()
  const items = useMemo(
    () =>
      ComboboxPrimitive.createItems(options, {
        getValue: (option) => option.value,
        getLabel: (option) => option.label,
      }),
    [options],
  )
  const selected = useMemo(
    () => value.map((idValue) => options.find((option) => option.value === idValue)?.value ?? idValue),
    [options, value],
  )

  return (
    <Combobox
      multiple
      items={items}
      value={selected}
      onValueChange={(next) => {
        const ids = Array.isArray(next) ? next.filter((item): item is string => typeof item === 'string') : []
        onChange(maxSelected ? ids.slice(0, maxSelected) : ids)
      }}
      disabled={disabled}
    >
      <ComboboxChips ref={anchor} className={cn('w-full', className)} aria-invalid={invalid || undefined}>
        {value.map((idValue) => {
          const option = options.find((item) => item.value === idValue)
          return (
            <ComboboxChip key={idValue} aria-label={option?.label ?? idValue}>
              {option?.label ?? idValue}
            </ComboboxChip>
          )
        })}
        <ComboboxChipsInput
          id={id}
          placeholder={value.length === 0 ? placeholder : 'Dodaj…'}
          onBlur={onBlur}
          disabled={disabled}
        />
      </ComboboxChips>
      <ComboboxContent anchor={anchor} className="w-(--anchor-width)">
        <ComboboxEmpty>{emptyText}</ComboboxEmpty>
        <ComboboxList>
          {(option: MultiSelectOption) => (
            <ComboboxItem
              key={option.value}
              value={option.value}
              disabled={
                !!maxSelected && value.length >= maxSelected && !value.includes(option.value)
              }
            >
              {option.label}
            </ComboboxItem>
          )}
        </ComboboxList>
      </ComboboxContent>
    </Combobox>
  )
}
