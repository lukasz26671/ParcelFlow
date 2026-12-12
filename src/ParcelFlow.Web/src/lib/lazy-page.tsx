import { lazy, Suspense, type ComponentType } from 'react'
import { TableListSkeleton } from '@/components/skeletons'

function RouteFallback() {
  return (
    <div className="p-6" aria-busy="true" aria-label="Ładowanie widoku">
      <TableListSkeleton rows={8} columns={4} />
    </div>
  )
}

/** Dynamic import helper */
export function lazyPage(
  loader: () => Promise<Record<string, ComponentType<any>>>,
  exportName: string,
) {
  const LazyComponent = lazy(async () => {
    const mod = await loader()
    const Component = mod[exportName]
    if (!Component) {
      throw new Error(`Brak eksportu "${exportName}" w lazy module.`)
    }
    return { default: Component }
  })

  return function LazyPage() {
    return (
      <Suspense fallback={<RouteFallback />}>
        <LazyComponent />
      </Suspense>
    )
  }
}
