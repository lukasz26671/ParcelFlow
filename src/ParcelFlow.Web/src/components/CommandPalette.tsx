import { useEffect, useMemo, useState } from 'react'
import { useQueries, useQuery } from '@tanstack/react-query'
import { useNavigate } from '@tanstack/react-router'
import {
  AlertTriangle,
  Boxes,
  ClipboardList,
  FlaskConical,
  LayoutDashboard,
  Package,
  PackageCheck,
  Plus,
  Settings,
  ShoppingCart,
  Stethoscope,
  Truck,
  Users,
  Workflow,
} from 'lucide-react'
import {
  CommandDialog,
  CommandEmpty,
  CommandGroup,
  CommandInput,
  CommandItem,
  CommandList,
  CommandSeparator,
  CommandShortcut,
} from '@/components/ui/command'
import { fetchCustomers } from '@/features/customers/api'
import { fetchExceptionCase, fetchExceptionCases } from '@/features/exceptions/api'
import { fetchOrder, fetchOrders } from '@/features/orders/api'
import { fetchPackage, fetchPackages } from '@/features/packages/api'
import { fetchProducts } from '@/features/products/api'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions, type Permission } from '@/features/session/types'
import { fetchShipment, fetchShipments } from '@/features/shipments/api'
import { useDebouncedValue } from '@/hooks/useDebouncedValue'
import { ApiProblemError } from '@/lib/api/errors'

type PaletteItem = {
  to: string
  label: string
  icon: typeof LayoutDashboard
  keywords?: string
  permission?: Permission | null
  usePathAccess?: boolean
}

type EntityHit = {
  kind: 'orders' | 'packages' | 'shipments' | 'exceptions' | 'customers' | 'products'
  id: string
  label: string
  detail: string
  value: string
}

const GUID_RE =
  /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i

/** Core destinations - one entry per area (no /work/* duplicates). */
const destinations: PaletteItem[] = [
  { to: '/', label: 'Pulpit', icon: LayoutDashboard, keywords: 'dashboard home', usePathAccess: true },
  { to: '/work', label: 'Stanowiska', icon: LayoutDashboard, keywords: 'tablet work packing sorting shipping supervisor', usePathAccess: true },
  { to: '/orders', label: 'Zamówienia', icon: ShoppingCart, keywords: 'orders zamowienia', usePathAccess: true },
  { to: '/packages', label: 'Paczki', icon: Package, keywords: 'packages paczki', usePathAccess: true },
  { to: '/packing', label: 'Pakowanie', icon: PackageCheck, keywords: 'packing pack', usePathAccess: true },
  { to: '/shipments', label: 'Wysyłki', icon: Truck, keywords: 'shipments wysylki', usePathAccess: true },
  {
    to: '/work/shipping-simulator',
    label: 'Symulator wysyłek',
    icon: FlaskConical,
    keywords: 'symulator simulation shipping seed',
    permission: Permissions.ShipmentsSimulate,
  },
  { to: '/exceptions', label: 'Incydenty', icon: AlertTriangle, keywords: 'exceptions incidents', usePathAccess: true },
  { to: '/conveyors', label: 'Sortownia', icon: Workflow, keywords: 'conveyor sorting sortownia', usePathAccess: true },
  { to: '/customers', label: 'Klienci', icon: Users, keywords: 'customers', usePathAccess: true },
  { to: '/products', label: 'Produkty', icon: Boxes, keywords: 'products sku', usePathAccess: true },
  { to: '/reports', label: 'Raporty', icon: ClipboardList, keywords: 'reports', usePathAccess: true },
  { to: '/system', label: 'System', icon: Stethoscope, keywords: 'health', usePathAccess: true },
  { to: '/settings', label: 'Ustawienia', icon: Settings, keywords: 'theme density', usePathAccess: true },
]

/** Shown on empty open - keep short. */
const idleShortcuts: PaletteItem[] = [
  { to: '/orders', label: 'Zamówienia', icon: ShoppingCart, usePathAccess: true },
  { to: '/packing', label: 'Pakowanie', icon: PackageCheck, permission: Permissions.PackagesPack },
  { to: '/packages', label: 'Paczki', icon: Package, usePathAccess: true },
  { to: '/shipments', label: 'Wysyłki', icon: Truck, usePathAccess: true },
  { to: '/exceptions', label: 'Incydenty', icon: AlertTriangle, usePathAccess: true },
  { to: '/work', label: 'Stanowiska', icon: LayoutDashboard, usePathAccess: true },
]

const createActions: PaletteItem[] = [
  { to: '/orders', label: 'Nowe zamówienie', icon: Plus, keywords: 'create order nowe', permission: Permissions.OrdersCreate },
  { to: '/exceptions', label: 'Nowy incydent', icon: AlertTriangle, keywords: 'create incident nowy', permission: Permissions.IncidentsCreate },
]

const entityIcons = {
  orders: ShoppingCart,
  packages: Package,
  shipments: Truck,
  exceptions: AlertTriangle,
  customers: Users,
  products: Boxes,
} as const

const entityPaths = {
  orders: '/orders',
  packages: '/packages',
  shipments: '/shipments',
  exceptions: '/exceptions',
  customers: '/customers',
  products: '/products',
} as const

const MAX_ENTITY_HITS = 6

function looksLikeIdQuery(raw: string): boolean {
  const q = raw.trim()
  if (q.length < 2) return false
  if (GUID_RE.test(q)) return true
  if (/\d/.test(q)) return true
  return /^[A-Z]{1,6}[-_/]/i.test(q)
}

async function tryById<T>(fn: () => Promise<T>): Promise<T | null> {
  try {
    return await fn()
  } catch (error) {
    if (error instanceof ApiProblemError && (error.status === 404 || error.status === 403)) {
      return null
    }
    return null
  }
}

function allowed(
  item: PaletteItem,
  canAccess: (p: string) => boolean,
  hasPermission: (p: Permission) => boolean,
) {
  if (item.usePathAccess) return canAccess(item.to)
  if (item.permission) return hasPermission(item.permission)
  return true
}

export function CommandPalette() {
  const navigate = useNavigate()
  const { hasPermission, canAccess } = useSession()
  const [open, setOpen] = useState(false)
  const [query, setQuery] = useState('')
  const debounced = useDebouncedValue(query, 250)
  const searchTerm = debounced.trim()
  const typing = query.trim().length > 0
  const idSearch = looksLikeIdQuery(searchTerm)
  const isGuid = GUID_RE.test(searchTerm)

  const canOrders = canAccess('/orders')
  const canPackages = canAccess('/packages')
  const canShipments = canAccess('/shipments')
  const canExceptions = canAccess('/exceptions')
  const canCustomers = canAccess('/customers')
  const canProducts = canAccess('/products')

  const idleItems = idleShortcuts.filter((c) => allowed(c, canAccess, hasPermission))
  const navItems = destinations.filter((c) => allowed(c, canAccess, hasPermission))
  const actionItems = createActions.filter((c) => allowed(c, canAccess, hasPermission))

  const isMac = useMemo(
    () => typeof navigator !== 'undefined' && /Mac|iPhone|iPad/.test(navigator.platform),
    [],
  )

  const listEnabled = open && idSearch && !isGuid
  const guidEnabled = open && isGuid

  const ordersQ = useQuery({
    queryKey: ['command-palette', 'orders', searchTerm],
    queryFn: () => fetchOrders({ search: searchTerm, page: 1, pageSize: 3 }),
    enabled: listEnabled && canOrders,
  })
  const packagesQ = useQuery({
    queryKey: ['command-palette', 'packages', searchTerm],
    queryFn: () => fetchPackages({ search: searchTerm, page: 1, pageSize: 3 }),
    enabled: listEnabled && canPackages,
  })
  const shipmentsQ = useQuery({
    queryKey: ['command-palette', 'shipments', searchTerm],
    queryFn: () => fetchShipments({ search: searchTerm, page: 1, pageSize: 3 }),
    enabled: listEnabled && canShipments,
  })
  const exceptionsQ = useQuery({
    queryKey: ['command-palette', 'exceptions', searchTerm],
    queryFn: () => fetchExceptionCases({ search: searchTerm, page: 1, pageSize: 3 }),
    enabled: listEnabled && canExceptions,
  })
  const customersQ = useQuery({
    queryKey: ['command-palette', 'customers', searchTerm],
    queryFn: () => fetchCustomers({ search: searchTerm, page: 1, pageSize: 2 }),
    enabled: listEnabled && canCustomers,
  })
  const productsQ = useQuery({
    queryKey: ['command-palette', 'products', searchTerm],
    queryFn: () => fetchProducts({ search: searchTerm, page: 1, pageSize: 2 }),
    enabled: listEnabled && canProducts,
  })

  const guidLookups = useQueries({
    queries: [
      {
        queryKey: ['command-palette', 'guid', 'order', searchTerm],
        queryFn: () => tryById(() => fetchOrder(searchTerm)),
        enabled: guidEnabled && canOrders,
      },
      {
        queryKey: ['command-palette', 'guid', 'package', searchTerm],
        queryFn: () => tryById(() => fetchPackage(searchTerm)),
        enabled: guidEnabled && canPackages,
      },
      {
        queryKey: ['command-palette', 'guid', 'shipment', searchTerm],
        queryFn: () => tryById(() => fetchShipment(searchTerm)),
        enabled: guidEnabled && canShipments,
      },
      {
        queryKey: ['command-palette', 'guid', 'exception', searchTerm],
        queryFn: () => tryById(() => fetchExceptionCase(searchTerm)),
        enabled: guidEnabled && canExceptions,
      },
    ],
  })

  const entityHits = useMemo((): EntityHit[] => {
    const hits: EntityHit[] = []
    const bump = (hit: EntityHit) => {
      if (hits.length >= MAX_ENTITY_HITS) return
      if (!hits.some((h) => h.kind === hit.kind && h.id === hit.id)) hits.push(hit)
    }

    for (const order of ordersQ.data?.items ?? []) {
      bump({
        kind: 'orders',
        id: order.id,
        label: order.orderNumber,
        detail: order.customerName,
        value: `${order.orderNumber} ${order.customerName} ${searchTerm}`,
      })
    }
    for (const pkg of packagesQ.data?.items ?? []) {
      bump({
        kind: 'packages',
        id: pkg.id,
        label: pkg.packageNumber,
        detail: pkg.orderNumber,
        value: `${pkg.packageNumber} ${pkg.orderNumber} ${searchTerm}`,
      })
    }
    for (const shipment of shipmentsQ.data?.items ?? []) {
      bump({
        kind: 'shipments',
        id: shipment.id,
        label: shipment.trackingNumber,
        detail: shipment.packageNumber,
        value: `${shipment.trackingNumber} ${shipment.packageNumber} ${searchTerm}`,
      })
    }
    for (const incident of exceptionsQ.data?.items ?? []) {
      bump({
        kind: 'exceptions',
        id: incident.id,
        label: incident.caseNumber,
        detail: incident.packageNumber ?? incident.status,
        value: `${incident.caseNumber} ${incident.packageNumber ?? ''} ${searchTerm}`,
      })
    }
    for (const customer of customersQ.data?.items ?? []) {
      bump({
        kind: 'customers',
        id: customer.id,
        label: customer.code,
        detail: customer.name,
        value: `${customer.code} ${customer.name} ${searchTerm}`,
      })
    }
    for (const product of productsQ.data?.items ?? []) {
      bump({
        kind: 'products',
        id: product.id,
        label: product.sku,
        detail: product.name,
        value: `${product.sku} ${product.name} ${searchTerm}`,
      })
    }

    const [orderById, packageById, shipmentById, exceptionById] = guidLookups
    if (orderById.data) {
      bump({
        kind: 'orders',
        id: orderById.data.id,
        label: orderById.data.orderNumber,
        detail: orderById.data.customerName,
        value: `${orderById.data.orderNumber} ${searchTerm}`,
      })
    }
    if (packageById.data) {
      bump({
        kind: 'packages',
        id: packageById.data.id,
        label: packageById.data.packageNumber,
        detail: packageById.data.orderNumber,
        value: `${packageById.data.packageNumber} ${searchTerm}`,
      })
    }
    if (shipmentById.data) {
      bump({
        kind: 'shipments',
        id: shipmentById.data.id,
        label: shipmentById.data.trackingNumber,
        detail: shipmentById.data.packageNumber,
        value: `${shipmentById.data.trackingNumber} ${searchTerm}`,
      })
    }
    if (exceptionById.data) {
      bump({
        kind: 'exceptions',
        id: exceptionById.data.id,
        label: exceptionById.data.caseNumber,
        detail: exceptionById.data.status,
        value: `${exceptionById.data.caseNumber} ${searchTerm}`,
      })
    }

    return hits
  }, [
    customersQ.data,
    exceptionsQ.data,
    guidLookups,
    ordersQ.data,
    packagesQ.data,
    productsQ.data,
    searchTerm,
    shipmentsQ.data,
  ])

  const searching =
    idSearch &&
    (ordersQ.isFetching ||
      packagesQ.isFetching ||
      shipmentsQ.isFetching ||
      exceptionsQ.isFetching ||
      customersQ.isFetching ||
      productsQ.isFetching ||
      guidLookups.some((q) => q.isFetching))

  useEffect(() => {
    const onKeyDown = (event: KeyboardEvent) => {
      if (event.key.toLowerCase() === 'k' && (event.metaKey || event.ctrlKey)) {
        event.preventDefault()
        setOpen((value) => !value)
      }
    }
    const onOpen = () => setOpen(true)
    window.addEventListener('keydown', onKeyDown)
    window.addEventListener('parcelflow:command-palette', onOpen)
    return () => {
      window.removeEventListener('keydown', onKeyDown)
      window.removeEventListener('parcelflow:command-palette', onOpen)
    }
  }, [])

  function go(to: string, hash?: string) {
    setOpen(false)
    setQuery('')
    void navigate(hash ? { to, hash } : { to })
  }

  function handleOpenChange(next: boolean) {
    setOpen(next)
    if (!next) setQuery('')
  }

  function renderItems(items: PaletteItem[], keyPrefix = '') {
    return items.map((item) => {
      const Icon = item.icon
      return (
        <CommandItem
          key={`${keyPrefix}${item.to}-${item.label}`}
          value={`${item.label} ${item.keywords ?? ''}`}
          onSelect={() => go(item.to)}
        >
          <Icon />
          <span>{item.label}</span>
        </CommandItem>
      )
    })
  }

  return (
    <CommandDialog
      open={open}
      onOpenChange={handleOpenChange}
      title="Paleta poleceń"
      description="Skróty, widoki lub numer dokumentu."
    >
      <CommandInput
        placeholder="Widok, akcja albo numer / ID…"
        value={query}
        onValueChange={setQuery}
      />
      <CommandList>
        <CommandEmpty>{searching ? 'Szukam…' : 'Brak wyników.'}</CommandEmpty>

        {idSearch && entityHits.length > 0 ? (
          <CommandGroup heading="Rekordy">
            {entityHits.map((hit) => {
              const Icon = entityIcons[hit.kind]
              return (
                <CommandItem
                  key={`${hit.kind}-${hit.id}`}
                  value={hit.value}
                  onSelect={() => go(entityPaths[hit.kind], hit.id)}
                >
                  <Icon />
                  <span className="truncate font-medium tabular-nums">{hit.label}</span>
                  <span className="text-muted-foreground truncate text-xs">{hit.detail}</span>
                </CommandItem>
              )
            })}
          </CommandGroup>
        ) : null}

        {!typing ? (
          <>
            <CommandGroup heading="Skróty">{renderItems(idleItems)}</CommandGroup>
            {actionItems.length > 0 ? (
              <>
                <CommandSeparator />
                <CommandGroup heading="Utwórz">{renderItems(actionItems, 'create-')}</CommandGroup>
              </>
            ) : null}
          </>
        ) : null}

        {typing && !idSearch ? (
          <>
            <CommandGroup heading="Przejdź">{renderItems(navItems)}</CommandGroup>
            {actionItems.length > 0 ? (
              <>
                <CommandSeparator />
                <CommandGroup heading="Utwórz">{renderItems(actionItems, 'create-')}</CommandGroup>
              </>
            ) : null}
          </>
        ) : null}

        {typing && idSearch && entityHits.length === 0 && !searching ? (
          <CommandGroup heading="Przejdź">{renderItems(navItems)}</CommandGroup>
        ) : null}
      </CommandList>
      <div className="text-muted-foreground border-t px-3 py-2 text-[11px]">
        {isMac ? '⌘' : 'Ctrl'}+K · wpisz widok albo wklej numer
        <CommandShortcut className="float-right">{isMac ? '⌘K' : 'Ctrl+K'}</CommandShortcut>
      </div>
    </CommandDialog>
  )
}
