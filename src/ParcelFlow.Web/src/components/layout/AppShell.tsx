import { Link, Outlet, useRouterState } from '@tanstack/react-router'
import { useEffect } from 'react'
import {
  AlertTriangle,
  BarChart3,
  Boxes,
  ClipboardList,
  FlaskConical,
  LayoutDashboard,
  LayoutGrid,
  Package,
  PackageCheck,
  Search,
  Settings,
  ShoppingCart,
  Stethoscope,
  Truck,
  Users,
  Workflow,
} from 'lucide-react'
import { CommandPalette } from '@/components/CommandPalette'
import { ImpersonationBanner } from '@/components/ImpersonationBanner'
import { useSession } from '@/features/session/SessionProvider'
import {
  Breadcrumb,
  BreadcrumbItem,
  BreadcrumbLink,
  BreadcrumbList,
  BreadcrumbPage,
  BreadcrumbSeparator,
} from '@/components/ui/breadcrumb'
import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import { UserMenu } from '@/components/layout/UserMenu'
import { Button } from '@/components/ui/button'
import { Separator } from '@/components/ui/separator'
import {
  Sidebar,
  SidebarContent,
  SidebarFooter,
  SidebarGroup,
  SidebarGroupContent,
  SidebarGroupLabel,
  SidebarHeader,
  SidebarInset,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarProvider,
  SidebarTrigger,
} from '@/components/ui/sidebar'
import { defaultLandingPath } from '@/features/session/workspace-config'
import { applyPreferences, loadPreferences, subscribeSystemTheme } from '@/lib/preferences'
import { APP_VERSION } from '@/lib/version'
import { cn } from '@/lib/utils'

type NavItem = {
  to: string
  label: string
  icon: typeof LayoutDashboard
}

const homeNav: NavItem[] = [{ to: '/', label: 'Pulpit', icon: LayoutDashboard }]

const salesNav: NavItem[] = [
  { to: '/orders', label: 'Zamówienia', icon: ShoppingCart },
  { to: '/customers', label: 'Klienci', icon: Users },
  { to: '/products', label: 'Produkty', icon: Boxes },
]

const fulfillmentNav: NavItem[] = [
  { to: '/packing', label: 'Pakowanie', icon: PackageCheck },
  { to: '/packages', label: 'Paczki', icon: Package },
  { to: '/conveyors', label: 'Sortownia', icon: Workflow },
  { to: '/shipments', label: 'Wysyłki', icon: Truck },
  { to: '/exceptions', label: 'Incydenty', icon: AlertTriangle },
]

const stationsNav: NavItem[] = [
  { to: '/work', label: 'Stanowiska', icon: LayoutGrid },
  { to: '/work/supervisor', label: 'Nadzór', icon: ClipboardList },
  { to: '/work/shipping-simulator', label: 'Symulator wysyłek', icon: FlaskConical },
]

const adminNav: NavItem[] = [
  { to: '/reports', label: 'Raporty', icon: BarChart3 },
  { to: '/system', label: 'System', icon: Stethoscope },
  { to: '/settings', label: 'Ustawienia', icon: Settings },
]

const allNav = [...homeNav, ...salesNav, ...fulfillmentNav, ...stationsNav, ...adminNav]
function pageTitle(pathname: string): string {
  if (pathname === '/access-denied') return 'Brak dostępu'
  const match = [...allNav]
    .filter((item) =>
      item.to === '/'
        ? pathname === '/'
        : pathname === item.to || pathname.startsWith(`${item.to}/`),
    )
    .sort((a, b) => b.to.length - a.to.length)[0]
  return match?.label ?? 'Nie znaleziono strony'
}

function NavGroup({
  label,
  items,
  pathname,
}: {
  label?: string
  items: NavItem[]
  pathname: string
}) {
  if (items.length === 0) return null
  return (
    <SidebarGroup className="px-1 group-data-[collapsible=icon]:px-0">
      {label ? (
        <SidebarGroupLabel className="text-sidebar-foreground/45 px-2 text-[10px] tracking-[0.14em] uppercase">
          {label}
        </SidebarGroupLabel>
      ) : null}
      <SidebarGroupContent>
        <SidebarMenu className="group-data-[collapsible=icon]:items-center">
          {items.map((item) => {
            const Icon = item.icon
            const isActive =
              item.to === '/' ? pathname === '/' : pathname.startsWith(item.to)
            return (
              <SidebarMenuItem
                key={item.to}
                className="group-data-[collapsible=icon]:flex group-data-[collapsible=icon]:justify-center"
              >
                <SidebarMenuButton
                  asChild
                  isActive={isActive}
                  tooltip={item.label}
                  className={cn(
                    'rounded-lg transition-colors',
                    isActive &&
                      'bg-sidebar-accent text-sidebar-accent-foreground relative font-medium before:bg-sidebar-primary before:absolute before:inset-y-1 before:left-0 before:w-0.5 before:rounded-full group-data-[collapsible=icon]:before:hidden',
                  )}
                >
                  <Link to={item.to}>
                    <Icon
                      className={cn(
                        'size-4',
                        isActive ? 'text-sidebar-primary' : 'text-sidebar-foreground/70',
                      )}
                    />
                    <span className="truncate">{item.label}</span>
                  </Link>
                </SidebarMenuButton>
              </SidebarMenuItem>
            )
          })}
        </SidebarMenu>
      </SidebarGroupContent>
    </SidebarGroup>
  )
}

export function AppShell() {
  const pathname = useRouterState({ select: (state) => state.location.pathname })
  const title = pageTitle(pathname)
  useDocumentTitle(title)
  const { session, canAccess } = useSession()
  const homePath = defaultLandingPath(session?.permissions ?? [])

  const visible = (items: NavItem[]) => items.filter((item) => canAccess(item.to))

  useEffect(() => {
    applyPreferences(loadPreferences())
    return subscribeSystemTheme()
  }, [])

  return (
    <SidebarProvider className="min-h-svh">
      <CommandPalette />
      <Sidebar collapsible="icon" className="border-sidebar-border border-r">
        <SidebarHeader className="gap-0 border-sidebar-border border-b px-3 py-4 group-data-[collapsible=icon]:items-center group-data-[collapsible=icon]:px-0 group-data-[collapsible=icon]:py-3">
          <Link
            to={homePath}
            title="ParcelFlow"
            className="flex items-center gap-3 px-1 outline-none focus-visible:ring-2 focus-visible:ring-sidebar-ring group-data-[collapsible=icon]:size-8 group-data-[collapsible=icon]:justify-center group-data-[collapsible=icon]:px-0"
          >
            <div className="bg-sidebar-primary text-sidebar-primary-foreground flex size-9 shrink-0 items-center justify-center rounded-lg group-data-[collapsible=icon]:size-8">
              <span className="font-heading text-sm font-bold tracking-wider group-data-[collapsible=icon]:text-xs">
                PF
              </span>
            </div>
            <span className="font-heading truncate text-lg leading-none font-semibold tracking-wide text-sidebar-foreground group-data-[collapsible=icon]:hidden">
              ParcelFlow
            </span>
          </Link>
        </SidebarHeader>

        <SidebarContent className="gap-4 py-3 group-data-[collapsible=icon]:gap-2 group-data-[collapsible=icon]:px-0">
          <NavGroup items={visible(homeNav)} pathname={pathname} />
          <NavGroup label="Sprzedaż" items={visible(salesNav)} pathname={pathname} />
          <NavGroup label="Realizacja" items={visible(fulfillmentNav)} pathname={pathname} />
          <NavGroup label="Stanowiska" items={visible(stationsNav)} pathname={pathname} />
          <NavGroup label="Administracja" items={visible(adminNav)} pathname={pathname} />
        </SidebarContent>

        <SidebarFooter className="border-sidebar-border border-t px-3 py-3 group-data-[collapsible=icon]:hidden">
          <div className="space-y-1">
            <p className="text-sidebar-foreground truncate text-xs font-medium">
              {session?.displayName ?? '-'}
            </p>
            <p className="text-sidebar-foreground/45 truncate text-[11px]">
              {session?.jobTitle ?? 'Sesja'} · v{APP_VERSION}
            </p>
          </div>
        </SidebarFooter>
      </Sidebar>

      <SidebarInset className="pf-floor min-h-svh overflow-hidden">
        <ImpersonationBanner />
        <header className="bg-background sticky top-0 z-20 flex h-12 shrink-0 items-center gap-3 border-b px-3 md:px-4">
          <SidebarTrigger className="bg-background text-foreground border-border hover:bg-muted shrink-0 border" />
          <Separator orientation="vertical" className="h-4" />
          <Breadcrumb className="min-w-0 flex-1">
            <BreadcrumbList>
              {pathname !== '/' ? (
                <>
                  <BreadcrumbItem className="hidden sm:inline-flex">
                    <BreadcrumbLink asChild>
                      <Link to={homePath}>ParcelFlow</Link>
                    </BreadcrumbLink>
                  </BreadcrumbItem>
                  <BreadcrumbSeparator className="hidden sm:block" />
                </>
              ) : null}
              <BreadcrumbItem>
                <BreadcrumbPage className="font-medium">{title}</BreadcrumbPage>
              </BreadcrumbItem>
            </BreadcrumbList>
          </Breadcrumb>
          <Button
            type="button"
            variant="outline"
            size="sm"
            className="text-muted-foreground hidden shrink-0 gap-2 md:inline-flex"
            onClick={() => window.dispatchEvent(new Event('parcelflow:command-palette'))}
          >
            <Search className="size-3.5" />
            Szukaj
            <kbd className="bg-muted rounded px-1.5 py-0.5 font-mono text-[10px]">Ctrl+K</kbd>
          </Button>
          <UserMenu />
        </header>

        <main className="mx-auto flex w-full max-w-[1600px] flex-1 flex-col p-4 md:p-6">
          <Outlet />
        </main>
      </SidebarInset>
    </SidebarProvider>
  )
}
