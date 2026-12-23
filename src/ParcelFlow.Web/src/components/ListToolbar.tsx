import { LoaderCircle, Search, X } from 'lucide-react'
import { InputGroup, InputGroupAddon, InputGroupButton, InputGroupInput } from '@/components/ui/input-group'
import { cn } from '@/lib/utils'

type Chip = {
  id: string
  label: string
}

type ListToolbarProps = {
  query: string
  onQueryChange: (value: string) => void
  placeholder?: string
  chips?: Chip[]
  activeChipId?: string
  onChipChange?: (id: string) => void
  countLabel?: string
  isFetching?: boolean
  className?: string
}

export function ListToolbar({
  query,
  onQueryChange,
  placeholder = 'Szukaj…',
  chips,
  activeChipId,
  onChipChange,
  countLabel,
  isFetching = false,
  className,
}: ListToolbarProps) {
  return (
    <div className={cn('grid gap-3', className)}>
      <InputGroup>
        <InputGroupAddon>
          <Search />
        </InputGroupAddon>
        <InputGroupInput
          value={query}
          onChange={(e) => onQueryChange(e.target.value)}
          placeholder={placeholder}
          aria-label={placeholder}
        />
        {query ? (
          <InputGroupAddon align="inline-end">
            <InputGroupButton
              size="icon-xs"
              onClick={() => onQueryChange('')}
              aria-label="Wyczyść wyszukiwanie"
            >
              <X />
            </InputGroupButton>
          </InputGroupAddon>
        ) : null}
      </InputGroup>
      {(chips && chips.length > 0) || countLabel || isFetching ? (
        <div className="flex flex-wrap items-center justify-between gap-3">
          {chips && onChipChange ? (
            <div
              className="border-border flex flex-wrap gap-0 border-b"
              role="tablist"
              aria-label="Filtr statusu"
            >
              {chips.map((chip) => (
                <button
                  key={chip.id}
                  type="button"
                  role="tab"
                  aria-selected={activeChipId === chip.id}
                  onClick={() => onChipChange(chip.id)}
                  className={cn(
                    'text-muted-foreground hover:text-foreground focus-visible:ring-ring -mb-px border-b-2 border-transparent px-3 py-1.5 text-xs font-medium tracking-wide transition-colors outline-none focus-visible:ring-2',
                    activeChipId === chip.id &&
                      'border-primary text-foreground',
                  )}
                >
                  {chip.label}
                </button>
              ))}
            </div>
          ) : (
            <span />
          )}
          <span className="flex items-center gap-2">
            {isFetching ? <LoaderCircle className="text-muted-foreground size-3.5 animate-spin" aria-label="Aktualizowanie listy" /> : null}
            {countLabel ? <span className="text-muted-foreground text-xs tabular-nums">{countLabel}</span> : null}
          </span>
        </div>
      ) : null}
    </div>
  )
}
