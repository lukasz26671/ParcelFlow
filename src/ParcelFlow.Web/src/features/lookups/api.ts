import { apiFetch } from '@/lib/api/client'
import type { CustomerLookup, ProductLookup } from '@/features/orders/types'
import type {
  EmployeeLookup,
  PackageTypeLookup,
  PackingStationLookup,
} from '@/features/packages/types'
import type {
  CarrierLookup,
  PackageLookup,
  SortingZoneLookup,
} from '@/features/shipments/types'
import type { ProductCategoryLookup } from '@/features/products/types'
import type { ExceptionReasonLookup, ShipmentLookup } from '@/features/exceptions/types'

export function fetchCustomerLookups() {
  return apiFetch<CustomerLookup[]>('/api/lookups/customers')
}

export function fetchProductLookups() {
  return apiFetch<ProductLookup[]>('/api/lookups/products')
}

export function fetchProductCategoryLookups() {
  return apiFetch<ProductCategoryLookup[]>('/api/lookups/product-categories')
}

export function fetchPackageTypeLookups() {
  return apiFetch<PackageTypeLookup[]>('/api/lookups/package-types')
}

export function fetchPackingStationLookups() {
  return apiFetch<PackingStationLookup[]>('/api/lookups/packing-stations')
}

export function fetchEmployeeLookups() {
  return apiFetch<EmployeeLookup[]>('/api/lookups/employees')
}

export function fetchCarrierLookups() {
  return apiFetch<CarrierLookup[]>('/api/lookups/carriers')
}

export function fetchSortingZoneLookups() {
  return apiFetch<SortingZoneLookup[]>('/api/lookups/sorting-zones')
}

export function fetchPackageLookups() {
  return apiFetch<PackageLookup[]>('/api/lookups/packages')
}

export function fetchShipmentLookups() {
  return apiFetch<ShipmentLookup[]>('/api/lookups/shipments')
}

export function fetchExceptionReasonLookups() {
  return apiFetch<ExceptionReasonLookup[]>('/api/lookups/exception-reasons')
}
