export type Session = {
  isAuthenticated: boolean
  userId: string | null
  displayName: string | null
  jobTitle: string | null
  personaKey: string | null
  employeeId: string | null
  roles: string[]
  permissions: string[]
  availableWorkspaces: string[]
  authMode: string | null
  isImpersonating: boolean
  impersonatorUserId: string | null
  impersonatorDisplayName: string | null
  impersonatorPersonaKey: string | null
}

export type DemoPersonaOption = {
  key: string
  displayName: string
  jobTitle: string
  employeeId: string | null
  roles: string[]
  availableWorkspaces: string[]
}

export const Permissions = {
  OrdersRead: 'Orders.Read',
  OrdersCreate: 'Orders.Create',
  PackagesRead: 'Packages.Read',
  PackagesPack: 'Packages.Pack',
  PackagesLabelPrint: 'Packages.Label.Print',
  SortationRead: 'Sortation.Read',
  SortationAssign: 'Sortation.Assign',
  ShipmentsRead: 'Shipments.Read',
  ShipmentsCreate: 'Shipments.Create',
  ShipmentsSimulate: 'Shipments.Simulate',
  IncidentsRead: 'Incidents.Read',
  IncidentsCreate: 'Incidents.Create',
  IncidentsResolve: 'Incidents.Resolve',
  ReportsRead: 'Reports.Read',
  UsersRead: 'Users.Read',
  UsersManage: 'Users.Manage',
  SystemRead: 'System.Read',
  SettingsManage: 'Settings.Manage',
} as const

export type Permission = (typeof Permissions)[keyof typeof Permissions]
