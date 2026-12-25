import { useMemo, useState } from 'react'
import { getErrorMessage } from '@/lib/api/errors'
import { useQuery } from '@tanstack/react-query'
import { createColumnHelper } from '@tanstack/react-table'
import { MoreHorizontal, Plus, Users } from 'lucide-react'
import { CreateCustomerDialog } from '@/components/CreateCustomerDialog'
import { EditCustomerDialog } from '@/components/EditCustomerDialog'
import { EntityDataTable, PaginationBar } from '@/components/data-table/EntityDataTable'
import { OperationalEmptyState } from '@/components/OperationalEmptyState'
import { ListToolbar } from '@/components/ListToolbar'
import { PageHeader } from '@/components/PageHeader'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader } from '@/components/ui/card'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { DetailPanelSkeleton, TableListSkeleton } from '@/components/skeletons'
import { fetchCustomers } from '@/features/customers/api'
import { CustomerDetailPanel } from '@/features/customers/customer-detail-panel'
import type { CustomerListItem } from '@/features/customers/types'
import { useEntityListState } from '@/hooks/useEntityListState'
import { useSyncedListSelection } from '@/hooks/useSyncedListSelection'
import { queryKeys } from '@/lib/query-keys'

const activityChips = [
  { id: 'all', label: 'Wszyscy' },
  { id: 'active', label: 'Aktywni' },
  { id: 'inactive', label: 'Nieaktywni' },
]

export function CustomersPage() {
  const [createOpen, setCreateOpen] = useState(false)
  const [editCustomerId, setEditCustomerId] = useState<string | null>(null)
  const [activityFilter, setActivityFilter] = useState('all')
  const list = useEntityListState({
    defaultSorting: [{ id: 'name', desc: false }],
    filterDeps: [activityFilter],
  })
  const {
    selectedId,
    setSelectedId,
    search,
    setSearch,
    debouncedSearch,
    page,
    setPage,
    pageSize,
    sorting,
    setSorting,
    sortBy,
    sortDir,
  } = list

  const listQuery = {
    search: debouncedSearch.trim() || undefined,
    isActive:
      activityFilter === 'active' ? true : activityFilter === 'inactive' ? false : undefined,
    page,
    pageSize,
    sortBy: sortBy ?? 'name',
    sortDir,
  }

  const customersQuery = useQuery({
    queryKey: queryKeys.customers.list(listQuery),
    queryFn: () => fetchCustomers(listQuery),
    placeholderData: (previousData) => previousData,
  })
  const customers = customersQuery.data?.items ?? []
  const totalCount = customersQuery.data?.totalCount ?? 0
  useSyncedListSelection(customers, selectedId, setSelectedId)

  const customerColumns = useMemo(() => {
    const helper = createColumnHelper<CustomerListItem>()
    return [
      helper.accessor('name', {
        header: 'Nazwa',
        cell: ({ row }) => (
          <div className="grid gap-0.5">
            <span className="font-medium">{row.original.name}</span>
            <span className="text-muted-foreground text-xs">
              {row.original.contactPerson ?? row.original.email ?? '—'}
            </span>
          </div>
        ),
      }),
      helper.accessor('code', {
        header: 'Kod',
        cell: (info) => <span className="tabular-nums">{info.getValue()}</span>,
      }),
      helper.accessor('city', {
        header: 'Miasto',
        cell: (info) => (
          <span className="text-muted-foreground">{info.getValue() ?? '-'}</span>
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
        header: 'Zamówienia',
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
              <DropdownMenuItem
                onClick={() => {
                  setSelectedId(row.original.id)
                  setEditCustomerId(row.original.id)
                }}
              >
                Edytuj
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        ),
      }),
    ]
  }, [setSelectedId])

  const selected = customers.find((c) => c.id === selectedId) ?? null

  return (
    <div className="grid gap-5">
      <PageHeader
        title="Klienci"
        description="Kartoteka odbiorców - dane do zamówień i etykiet."
        actions={
          <Button type="button" size="sm" onClick={() => setCreateOpen(true)}>
            <Plus className="size-4" />
            Nowy klient
          </Button>
        }
      />

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.25fr)_minmax(20rem,0.75fr)]">
        <Card className="min-h-[18rem] min-w-0 overflow-hidden py-0">
          <CardHeader className="border-b px-4 py-3 [.border-b]:pb-3">
            <ListToolbar
              query={search}
              onQueryChange={setSearch}
              placeholder="Nazwa, kod, miasto, identyfikator…"
              chips={activityChips}
              activeChipId={activityFilter}
              onChipChange={setActivityFilter}
              countLabel={`${totalCount}`}
              isFetching={customersQuery.isFetching}
            />
          </CardHeader>
          <CardContent className="flex flex-1 flex-col px-0 pt-0">
            {customersQuery.isLoading ? <TableListSkeleton columns={6} rows={4} variant="customers" /> : null}
            {customersQuery.isError ? (
              <div className="p-4">
                <Alert variant="destructive">
                  <AlertTitle>Nie udało się pobrać klientów</AlertTitle>
                  <AlertDescription>
                    {getErrorMessage(customersQuery.error)}
                  </AlertDescription>
                </Alert>
              </div>
            ) : null}
            {!customersQuery.isLoading && !customersQuery.isError ? (
              <EntityDataTable
                className="[&_th:nth-child(n+4)]:hidden [&_td:nth-child(n+4)]:hidden sm:[&_th:nth-child(n+4)]:table-cell sm:[&_td:nth-child(n+4)]:table-cell"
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
            <div className="mt-auto">
            <PaginationBar
              page={page}
              pageSize={pageSize}
              total={totalCount}
              onPageChange={setPage}
              hasActiveFilters={!!search || activityFilter !== 'all'}
              onClearFilters={() => {
                setSearch('')
                setActivityFilter('all')
              }}
            />
            </div>
          </CardContent>
        </Card>

        <Card className="min-w-0 xl:self-start">
          <CardContent>
            {selected ? (
              <CustomerDetailPanel
                customerId={selected.id}
                onEdit={() => setEditCustomerId(selected.id)}
              />
            ) : customersQuery.isLoading ? (
              <DetailPanelSkeleton variant="customer" />
            ) : (
              <OperationalEmptyState
                icon={<Users />}
                title="Wybierz klienta"
                description="Kliknij wiersz na liście."
              />
            )}
          </CardContent>
        </Card>
      </div>

      <CreateCustomerDialog
        open={createOpen}
        onOpenChange={setCreateOpen}
        onCreated={(created) => setSelectedId(created.id)}
      />
      <EditCustomerDialog
        customerId={editCustomerId}
        open={!!editCustomerId}
        onOpenChange={(open) => {
          if (!open) setEditCustomerId(null)
        }}
      />
    </div>
  )
}
