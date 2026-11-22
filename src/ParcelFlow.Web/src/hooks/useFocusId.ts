import { useEffect } from 'react'
import { useRouterState } from '@tanstack/react-router'

/** Syncs `#id` hash into local selection state. */
export function useFocusId(setSelectedId: (id: string) => void) {
  const hash = useRouterState({ select: (state) => state.location.hash })

  useEffect(() => {
    const id = hash.replace(/^#/, '')
    if (id) setSelectedId(id)
  }, [hash, setSelectedId])
}
