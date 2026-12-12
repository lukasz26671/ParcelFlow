import {
  flexRender,
  getCoreRowModel,
  useReactTable,
  type ColumnDef,
  type OnChangeFn,
  type SortingState,
} from '@tanstack/react-table'
import { ArrowDown, ArrowUp, ArrowUpDown } from 'lucide-react'
import { Button } from '@/components/ui/button'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import { cn } from '@/lib/utils'

type EntityDataTableProps<TData> = {
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  columns: ColumnDef<TData, any>[]
  data: TData[]
  sorting?: SortingState
  onSortingChange?: OnChangeFn<SortingState>
  selectedId?: string | null
  getRowId: (row: TData) => string
  onRowClick?: (row: TData) => void
  empty?: React.ReactNode
  className?: string
}

export function EntityDataTable<TData>({
  columns,
  data,
  sorting,
  onSortingChange,
  selectedId,
  getRowId,
  onRowClick,
  empty,
  className,
}: EntityDataTableProps<TData>) {
  const table = useReactTable({
    data,
    columns,
    state: { sorting },
    onSortingChange,
    getCoreRowModel: getCoreRowModel(),
    getRowId: (row) => getRowId(row),
    manualSorting: true,
  })

  if (data.length === 0 && empty) {
    return <>{empty}</>
  }

  return (
    <Table className={className}>
      <TableHeader>
        {table.getHeaderGroups().map((headerGroup) => (
          <TableRow key={headerGroup.id}>
            {headerGroup.headers.map((header) => {
              const canSort = header.column.getCanSort()
              const sorted = header.column.getIsSorted()
              return (
                <TableHead key={header.id} className="px-4">
                  {header.isPlaceholder ? null : canSort ? (
                    <Button
                      type="button"
                      variant="ghost"
                      size="sm"
                      className="-ml-2 h-7 gap-1 px-2 font-medium"
                      onClick={header.column.getToggleSortingHandler()}
                    >
                      {flexRender(header.column.columnDef.header, header.getContext())}
                      {sorted === 'asc' ? (
                        <ArrowUp className="size-3.5" />
                      ) : sorted === 'desc' ? (
                        <ArrowDown className="size-3.5" />
                      ) : (
                        <ArrowUpDown className="text-muted-foreground size-3.5" />
                      )}
                    </Button>
                  ) : (
                    flexRender(header.column.columnDef.header, header.getContext())
                  )}
                </TableHead>
              )
            })}
          </TableRow>
        ))}
      </TableHeader>
      <TableBody>
        {table.getRowModel().rows.map((row) => {
          const id = getRowId(row.original)
          const selected = selectedId === id
          const interactive = Boolean(onRowClick)
          return (
            <TableRow
              key={row.id}
              data-state={selected ? 'selected' : undefined}
              aria-selected={interactive ? selected : undefined}
              tabIndex={interactive ? 0 : undefined}
              className={cn(interactive && 'cursor-pointer')}
              onClick={() => onRowClick?.(row.original)}
              onKeyDown={(event) => {
                if (!onRowClick) return
                if (event.key === 'Enter' || event.key === ' ') {
                  event.preventDefault()
                  onRowClick(row.original)
                }
              }}
            >
              {row.getVisibleCells().map((cell) => (
                <TableCell key={cell.id} className="px-4">
                  {flexRender(cell.column.columnDef.cell, cell.getContext())}
                </TableCell>
              ))}
            </TableRow>
          )
        })}
      </TableBody>
    </Table>
  )
}

type PaginationBarProps = {
  page: number
  pageSize: number
  total: number
  onPageChange: (page: number) => void
  onClearFilters?: () => void
  hasActiveFilters?: boolean
}

export function PaginationBar({
  page,
  pageSize,
  total,
  onPageChange,
  onClearFilters,
  hasActiveFilters,
}: PaginationBarProps) {
  const pageCount = Math.max(1, Math.ceil(total / pageSize))
  const from = total === 0 ? 0 : (page - 1) * pageSize + 1
  const to = Math.min(page * pageSize, total)

  return (
    <div className="flex flex-wrap items-center justify-between gap-3 border-t px-4 py-3">
      <p className="text-muted-foreground text-xs tabular-nums">
        {total === 0 ? 'Brak wyników' : `${from}–${to} z ${total}`}
      </p>
      <div className="flex flex-wrap items-center gap-2">
        {hasActiveFilters && onClearFilters ? (
          <Button type="button" variant="ghost" size="sm" onClick={onClearFilters}>
            Wyczyść filtry
          </Button>
        ) : null}
        <Button
          type="button"
          variant="outline"
          size="sm"
          disabled={page <= 1}
          onClick={() => onPageChange(page - 1)}
        >
          Poprzednia
        </Button>
        <span className="text-muted-foreground text-xs tabular-nums">
          {page} / {pageCount}
        </span>
        <Button
          type="button"
          variant="outline"
          size="sm"
          disabled={page >= pageCount}
          onClick={() => onPageChange(page + 1)}
        >
          Następna
        </Button>
      </div>
    </div>
  )
}
