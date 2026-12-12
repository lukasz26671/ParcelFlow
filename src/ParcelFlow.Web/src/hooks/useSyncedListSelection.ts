import { useEffect } from 'react'

/** Keep selection on the current page: clear when empty, else pick first if missing. */
export function useSyncedListSelection<T extends { id: string }>(
  items: T[],
  selectedId: string | null,
  setSelectedId: (id: string | null) => void,
) {
  useEffect(() => {
    if (!items.length) {
      if (selectedId) setSelectedId(null)
      return
    }

    if (selectedId && items.some((item) => item.id === selectedId)) return
    setSelectedId(items[0]!.id)
  }, [items, selectedId, setSelectedId])
}
