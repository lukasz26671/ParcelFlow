import { useEffect, useMemo, useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { createColumnHelper, type SortingState } from '@tanstack/react-table'
import { MoreHorizontal, Plus, Users } from 'lucide-react'
import { CreateCustomerDialog } from '@/components/CreateCustomerDialog'
import { EntityDataTable, PaginationBar } from '@/components/data-table/EntityDataTable'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { ListToolbar } from '@/components/ListToolbar'
import { PageHeader } from '@/components/PageHeader'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { DetailPanelSkeleton, TableListSkeleton } from '@/components/skeletons'
import { fetchCustomers } from '@/features/customers/api'
import type { CustomerListItem } from '@/features/customers/types'
import { useDebouncedValue } from '@/hooks/useDebouncedValue'
import { useFocusId } from '@/hooks/useFocusId'
import { formatDateTime } from '@/lib/format'

const activityChips = [
  { id: 'all', label: 'Wszyscy' },
  { id: 'active', label: 'Aktywni' },
  { id: 'inactive', label: 'Nieaktywni' },
]

export function CustomersPage() {
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [createOpen, setCreateOpen] = useState(false)
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, 300)
  const [activityFilter, setActivityFilter] = useState('all')
  const [page, setPage] = useState(1)
  const [sorting, setSorting] = useState<SortingState>([{ id: 'name', desc: false }])
  useFocusId(setSelectedId)

  const sortBy = sorting[0]?.id ?? 'name'
  const sortDir = sorting[0]?.desc ? 'desc' : 'asc'
  const listQuery = {
    search: debouncedSearch.trim() || undefined,
    isActive:
      activityFilter === 'active' ? true : activityFilter === 'inactive' ? false : undefined,
    page,
    pageSize: 20,
    sortBy,
    sortDir: sortDir as 'asc' | 'desc',
  }

  const customersQuery = useQuery({
    queryKey: ['customers', listQuery],
    queryFn: () => fetchCustomers(listQuery),
  })
  const customers = customersQuery.data?.items ?? []
  const totalCount = customersQuery.data?.totalCount ?? 0

  useEffect(() => {
    setPage(1)
  }, [debouncedSearch, activityFilter, sortBy, sortDir])

  useEffect(() => {
    if (!customers.length || selectedId) return
    setSelectedId(customers[0]!.id)
  }, [customers, selectedId])

  const customerColumns = useMemo(() => {
    const helper = createColumnHelper<CustomerListItem>()
    return [
      helper.accessor('name', {
        header: 'Nazwa',
        cell: (info) => <span className="font-medium">{info.getValue()}</span>,
      }),
      helper.accessor('code', {
        header: 'Kod',
        cell: (info) => <span className="tabular-nums">{info.getValue()}</span>,
      }),
      helper.accessor('city', {
        header: 'Miasto',
        cell: (info) => (
          <span className="text-muted-foreground">{info.getValue() ?? '—'}</span>
        ),
      }),
      helper.accessor('isActive', {
        header: 'Status',
        enableSorting: false,
        cell: (info) => (
          <Badge variant={info.getValue() ? 'secondary' : 'outline'}>
            {info.getValue() ? 'Aktywny' : 'Nieaktywny'}
          </Badge>
        ),
      }),
      helper.accessor('orderCount', {
        header: 'Zam.',
        cell: (info) => (
          <span className="block text-right tabular-nums">{info.getValue()}</span>
        ),
      }),
      helper.display({
        id: 'actions',
        header: '',
        enableSorting: false,
        cell: ({ row }) => (
          <DropdownMenu>
            <DropdownMenuTrigger asChild>
              <Button
                type="button"
                variant="ghost"
                size="icon-xs"
                onClick={(e) => e.stopPropagation()}
                aria-label="Akcje wiersza"
              >
                <MoreHorizontal className="size-4" />
              </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end" onClick={(e) => e.stopPropagation()}>
              <DropdownMenuItem onClick={() => setSelectedId(row.original.id)}>
                Otwórz szczegóły
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        ),
      }),
    ]
  }, [])

  const selected = customers.find((c) => c.id === selectedId) ?? null

  return (
    <div className="grid gap-5">
      <PageHeader
        title="Klienci"
        description="Kartoteka odbiorców — dane do zamówień i etykiet."
        actions={
          <Button type="button" size="sm" onClick={() => setCreateOpen(true)}>
            <Plus className="size-4" />
            Nowy klient
          </Button>
        }
      />

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.2fr)_minmax(17rem,0.8fr)]">
        <Card className="overflow-hidden py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <ListToolbar
              query={search}
              onQueryChange={setSearch}
              placeholder="Nazwa, kod, miasto…"
              chips={activityChips}
              activeChipId={activityFilter}
              onChipChange={setActivityFilter}
              countLabel={`${totalCount}`}
            />
          </CardHeader>
          <CardContent className="px-0 pt-0">
            {customersQuery.isLoading ? <TableListSkeleton columns={6} rows={7} /> : null}
            {customersQuery.isError ? (
              <div className="p-4">
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać klientów</AlertTitle>
                  <AlertDescription>
                    {customersQuery.error instanceof Error
                      ? customersQuery.error.message
                      : 'Nieznany błąd.'}
                  </AlertDescription>
                </Alert>
              </div>
            ) : null}
            {!customersQuery.isLoading && !customersQuery.isError ? (
              <EntityDataTable
                columns={customerColumns}
                data={customers}
                sorting={sorting}
                onSortingChange={setSorting}
                selectedId={selectedId}
                getRowId={(row) => row.id}
                onRowClick={(row) => setSelectedId(row.id)}
                empty={
                  <div className="p-4">
                    <OperationalEmptyState
                      icon={<Users />}
                      title={
                        search || activityFilter !== 'all'
                          ? 'Brak wyników dla filtrów'
                          : 'Brak klientów'
                      }
                      description={
                        search || activityFilter !== 'all'
                          ? 'Zmień filtr albo wyczyść wyszukiwanie.'
                          : 'Dodaj klienta, żeby móc przyjmować zamówienia.'
                      }
                      action={
                        <Button type="button" size="sm" onClick={() => setCreateOpen(true)}>
                          Nowy klient
                        </Button>
                      }
                    />
                  </div>
                }
              />
            ) : null}
            <PaginationBar
              page={page}
              pageSize={20}
              total={totalCount}
              onPageChange={setPage}
              hasActiveFilters={!!search || activityFilter !== 'all'}
              onClearFilters={() => {
                setSearch('')
                setActivityFilter('all')
              }}
            />
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="border-b [.border-b]:pb-3">
            <CardTitle>Szczegóły</CardTitle>
          </CardHeader>
          <CardContent className="pt-4">
            {!selectedId ? (
              <OperationalEmptyState
                icon={<Users />}
                title="Wybierz klienta"
                description="Kliknij wiersz na liście."
              />
            ) : customersQuery.isLoading ? (
              <DetailPanelSkeleton />
            ) : !selected ? (
              <OperationalEmptyState
                icon={<Users />}
                title="Wybierz klienta"
                description="Kliknij wiersz na liście."
              />
            ) : (
              <dl className="grid gap-3 text-sm">
                <div>
                  <dt className="text-muted-foreground text-xs">Nazwa</dt>
                  <dd className="text-lg font-semibold">{selected.name}</dd>
                  <dd className="text-muted-foreground text-xs tabular-nums">{selected.code}</dd>
                </div>
                <div className="grid grid-cols-2 gap-3">
                  <div>
                    <dt className="text-muted-foreground text-xs">E-mail</dt>
                    <dd>{selected.email ?? '—'}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Lokalizacja</dt>
                    <dd>
                      {selected.city ?? '—'}
                      {selected.country ? `, ${selected.country}` : ''}
                    </dd>
                  </div>
                </div>
                <div className="grid grid-cols-2 gap-3">
                  <div>
                    <dt className="text-muted-foreground text-xs">Dodano</dt>
                    <dd>{formatDateTime(selected.createdAtUtc)}</dd>
                  </div>
                  <div>
                    <dt className="text-muted-foreground text-xs">Zamówienia</dt>
                    <dd className="font-semibold tabular-nums">{selected.orderCount}</dd>
                  </div>
                </div>
                <Badge variant={selected.isActive ? 'secondary' : 'outline'} className="w-fit">
                  {selected.isActive ? 'Aktywny' : 'Nieaktywny'}
                </Badge>
              </dl>
            )}
          </CardContent>
        </Card>
      </div>

      <CreateCustomerDialog
        open={createOpen}
        onOpenChange={setCreateOpen}
        onCreated={(created) => setSelectedId(created.id)}
      />
    </div>
  )
}