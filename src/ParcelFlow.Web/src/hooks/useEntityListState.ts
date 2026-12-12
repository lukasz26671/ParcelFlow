import { useEffect, useState } from 'react'
import type { SortingState } from '@tanstack/react-table'
import { useDebouncedValue } from '@/hooks/useDebouncedValue'
import { useFocusId } from '@/hooks/useFocusId'

type UseEntityListStateOptions = {
  defaultSorting?: SortingState
  pageSize?: number
  /** Extra filter values that should reset page to 1. */
  filterDeps?: readonly unknown[]
}

/** Shared master–detail list chrome: search, paging, sort, hash focus. Pair with useSyncedListSelection. */
export function useEntityListState(options: UseEntityListStateOptions = {}) {
  const {
    defaultSorting = [{ id: 'name', desc: false }],
    pageSize = 20,
    filterDeps = [],
  } = options

  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, 300)
  const [page, setPage] = useState(1)
  const [sorting, setSorting] = useState<SortingState>(defaultSorting)

  useFocusId(setSelectedId)

  const sortBy = sorting[0]?.id
  const sortDir = sorting[0]?.desc ? 'desc' : 'asc'
  const filterSignature = filterDeps.map(String).join('|')

  useEffect(() => {
    setPage(1)
  }, [debouncedSearch, sortBy, sortDir, filterSignature])

  return {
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
    sortDir: sortDir as 'asc' | 'desc',
  }
}
