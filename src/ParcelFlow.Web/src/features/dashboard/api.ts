import { apiFetch } from '@/lib/api/client'

export type DashboardRecentOrder = {
  id: string
  orderNumber: string
  customerName: string
  status: string
  orderedAtUtc: string
  totalAmount: number
}

export type DashboardRecentCustomer = {
  id: string
  code: string
  name: string
  isActive: boolean
  lastOrderAtUtc: string
}

export type DashboardSummary = {
  customerCount: number
  activeCustomerCount: number
  productCount: number
  activeProductCount: number
  orderCount: number
  pendingOrderCount: number
  orderValueTotal: number
  recentOrders: DashboardRecentOrder[]
  recentCustomers: DashboardRecentCustomer[]
}

export function fetchDashboardSummary() {
  return apiFetch<DashboardSummary>('/api/dashboard/summary')
}
