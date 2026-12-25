import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Plus, RefreshCw, Trash2 } from 'lucide-react'
import { toast } from 'sonner'
import { LookupCombobox } from '@/components/LookupCombobox'
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from '@/components/ui/alert-dialog'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import {
  addOrderItem,
  fetchProductLookups,
  refreshOrderItemPrice,
  removeOrderItem,
  updateOrderItem,
} from '@/features/orders/api'
import { isValidDiscountValue } from './discount'
import type { DiscountType, OrderItem } from '@/features/orders/types'
import {
  API_ERROR_CODES,
  getErrorMessage,
  isApiErrorCode,
  isApiProblemError,
} from '@/lib/api/errors'
import { formatMoney } from '@/lib/format'

type OrderItemsEditorProps = {
  orderId: string
  items: OrderItem[]
  canEdit: boolean
}

export function OrderItemsEditor({ orderId, items, canEdit }: OrderItemsEditorProps) {
  const queryClient = useQueryClient()
  const [newProductId, setNewProductId] = useState('')
  const [newQuantity, setNewQuantity] = useState(1)
  const [newDiscountType, setNewDiscountType] = useState<'None' | DiscountType>('None')
  const [newDiscountValue, setNewDiscountValue] = useState('')
  const [qtyDrafts, setQtyDrafts] = useState<Record<string, number>>({})

  const productsQuery = useQuery({
    queryKey: ['lookups', 'products'],
    queryFn: fetchProductLookups,
    enabled: canEdit,
  })

  const productOptions = (productsQuery.data ?? [])
    .filter((p) => p.isActive)
    .map((p) => ({ value: p.id, label: `${p.sku} - ${p.name}` }))

  const existingProductIds = new Set(items.map((i) => i.productId))
  const addProductOptions = productOptions.filter((o) => !existingProductIds.has(o.value))

  async function refreshOrder() {
    await queryClient.invalidateQueries({ queryKey: ['orders'] })
    await queryClient.invalidateQueries({ queryKey: ['orders', orderId] })
  }

  const addMutation = useMutation({
    mutationFn: (discount: { discountType: DiscountType | null; discountValue: number | null }) =>
      addOrderItem(orderId, {
        productId: newProductId,
        quantity: Number(newQuantity),
        ...discount,
      }),
    meta: { suppressGlobalError: true },
    onSuccess: async () => {
      toast.success('Dodano pozycję')
      setNewProductId('')
      setNewQuantity(1)
      setNewDiscountType('None')
      setNewDiscountValue('')
      await refreshOrder()
    },
    onError: (error) => toast.error(getErrorMessage(error, 'Nie udało się dodać pozycji.')),
  })

  const updateMutation = useMutation({
    mutationFn: ({ itemId, quantity }: { itemId: string; quantity: number }) =>
      updateOrderItem(orderId, itemId, quantity),
    meta: { suppressGlobalError: true },
    onSuccess: async (_data, vars) => {
      toast.success('Zaktualizowano ilość')
      setQtyDrafts((prev) => {
        const next = { ...prev }
        delete next[vars.itemId]
        return next
      })
      await refreshOrder()
    },
    onError: (error) => toast.error(getErrorMessage(error, 'Nie udało się zapisać ilości.')),
  })

  const removeMutation = useMutation({
    mutationFn: (itemId: string) => removeOrderItem(orderId, itemId),
    meta: { suppressGlobalError: true },
    onSuccess: async () => {
      toast.success('Usunięto pozycję')
      await refreshOrder()
    },
    onError: (error) => toast.error(getErrorMessage(error, 'Nie udało się usunąć pozycji.')),
  })

  const refreshPriceMutation = useMutation({
    mutationFn: (itemId: string) => refreshOrderItemPrice(orderId, itemId),
    meta: { suppressGlobalError: true },
    onSuccess: async () => {
      toast.success('Zaktualizowano cenę pozycji')
      await refreshOrder()
    },
    onError: (error) => toast.error(getErrorMessage(error, 'Nie udało się zaktualizować ceny.')),
  })

  const isBusy =
    addMutation.isPending ||
    updateMutation.isPending ||
    removeMutation.isPending ||
    refreshPriceMutation.isPending
  const parsedNewDiscountValue = Number(newDiscountValue)
  const isNewDiscountValid =
    newDiscountType === 'None' ||
    (newDiscountValue.trim() !== '' &&
      Number.isFinite(parsedNewDiscountValue) &&
      isValidDiscountValue(newDiscountType, parsedNewDiscountValue))

  return (
    <div className="grid gap-3">
      {!canEdit ? (
        <p className="text-muted-foreground text-xs">
          Pozycje można zmieniać tylko w zamówieniu przyjętym, przed rozpoczęciem pakowania.
        </p>
      ) : null}
      <Table>
        <TableHeader>
          <TableRow>
            <TableHead className="bg-background sticky left-0 z-20 min-w-56">Produkt</TableHead>
            <TableHead>Ilość</TableHead>
            <TableHead className="text-right">VAT</TableHead>
            <TableHead className="text-right">Netto</TableHead>
            {canEdit ? <TableHead className="w-28" /> : null}
          </TableRow>
        </TableHeader>
        <TableBody>
          {items.map((item) => {
            const draftQty = qtyDrafts[item.id] ?? item.quantity
            const qtyDirty = draftQty !== item.quantity
            const currentProduct = productsQuery.data?.find((product) => product.id === item.productId)
            const hasPriceChange =
              currentProduct != null && currentProduct.unitPrice !== item.unitPrice
            return (
              <TableRow key={item.id}>
                <TableCell className="bg-background sticky left-0 z-10 min-w-56">
                  <div>{item.productName}</div>
                  <div className="text-muted-foreground text-xs tabular-nums">{item.productSku}</div>
                  {item.discountAmount > 0 ? (
                    <div className="text-muted-foreground text-xs tabular-nums">
                      Rabat: -{formatMoney(item.discountAmount)}
                      {item.discountType === 'Percentage' ? ` (${item.discountValue}%)` : ''}
                    </div>
                  ) : null}
                  {hasPriceChange && currentProduct ? (
                    <div className="text-muted-foreground mt-1 flex flex-wrap items-center gap-x-2 gap-y-1 text-xs">
                      <span>Cena w kartotece: {formatMoney(currentProduct.unitPrice)}</span>
                      <Button
                        type="button"
                        size="sm"
                        variant="outline"
                        className="h-7 gap-1 px-2"
                        disabled={isBusy}
                        onClick={() => refreshPriceMutation.mutate(item.id)}
                      >
                        <RefreshCw className="size-3" />
                        Aktualizuj cenę
                      </Button>
                    </div>
                  ) : null}
                </TableCell>
                <TableCell className="tabular-nums">
                  {canEdit ? (
                    <Input
                      type="number"
                      min={1}
                      max={10000}
                      className="h-8 w-24"
                      value={draftQty}
                      disabled={isBusy}
                      onChange={(e) =>
                        setQtyDrafts((prev) => ({
                          ...prev,
                          [item.id]: Number(e.target.value),
                        }))
                      }
                    />
                  ) : (
                    item.quantity
                  )}
                </TableCell>
                <TableCell className="text-right tabular-nums">{item.vatPercent}%</TableCell>
                <TableCell className="text-right tabular-nums">
                  {formatMoney(item.lineTotal)}
                </TableCell>
                {canEdit ? (
                  <TableCell>
                    <div className="flex justify-end gap-1">
                      {qtyDirty ? (
                        <Button
                          type="button"
                          size="sm"
                          variant="outline"
                          disabled={isBusy || draftQty < 1}
                          onClick={() =>
                            updateMutation.mutate({ itemId: item.id, quantity: draftQty })
                          }
                        >
                          Zapisz
                        </Button>
                      ) : null}
                      <AlertDialog>
                        <AlertDialogTrigger asChild>
                          <Button
                            type="button"
                            size="icon-sm"
                            variant="ghost"
                            disabled={isBusy || items.length <= 1}
                            aria-label="Usuń pozycję"
                          >
                            <Trash2 className="size-4" />
                          </Button>
                        </AlertDialogTrigger>
                        <AlertDialogContent>
                          <AlertDialogHeader>
                            <AlertDialogTitle>Usunąć pozycję?</AlertDialogTitle>
                            <AlertDialogDescription>
                              {item.productName} ({item.productSku}) zostanie usunięty z zamówienia.
                            </AlertDialogDescription>
                          </AlertDialogHeader>
                          <AlertDialogFooter>
                            <AlertDialogCancel>Anuluj</AlertDialogCancel>
                            <AlertDialogAction
                              onClick={() => removeMutation.mutate(item.id)}
                            >
                              Usuń
                            </AlertDialogAction>
                          </AlertDialogFooter>
                        </AlertDialogContent>
                      </AlertDialog>
                    </div>
                  </TableCell>
                ) : null}
              </TableRow>
            )
          })}
        </TableBody>
      </Table>

      {canEdit ? (
        <div className="border-border grid gap-3 rounded-xl border p-3">
          <Label>Dodaj pozycję</Label>
          <div className="grid gap-3 sm:grid-cols-[1fr_6rem_auto]">
            <LookupCombobox
              value={newProductId}
              onChange={setNewProductId}
              options={addProductOptions}
              placeholder={
                addProductOptions.length ? 'Wybierz produkt…' : 'Wszystkie produkty są już w zamówieniu'
              }
              disabled={addProductOptions.length === 0}
            />
            <Input
              type="number"
              min={1}
              max={10000}
              value={newQuantity}
              onChange={(e) => setNewQuantity(Number(e.target.value))}
            />
            <Button
              type="button"
              variant="outline"
              className="gap-2"
              disabled={
                !newProductId ||
                newQuantity < 1 ||
                isBusy ||
                addProductOptions.length === 0 ||
                !isNewDiscountValid
              }
              onClick={() =>
                addMutation.mutate({
                  discountType: newDiscountType === 'None' ? null : newDiscountType,
                  discountValue:
                    newDiscountType === 'None' ? null : parsedNewDiscountValue,
                })
              }
            >
              <Plus className="size-4" />
              Dodaj
            </Button>
          </div>
          <div className="grid gap-3 sm:grid-cols-2">
            <div className="grid gap-2">
              <Label htmlFor="new-item-discount-type">Rabat pozycji</Label>
              <select
                id="new-item-discount-type"
                className="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 text-sm"
                value={newDiscountType}
                onChange={(event) =>
                  setNewDiscountType(event.target.value as 'None' | DiscountType)
                }
              >
                <option value="None">Brak</option>
                <option value="FixedAmount">Kwota</option>
                <option value="Percentage">Procent</option>
              </select>
            </div>
            {newDiscountType !== 'None' ? (
              <div className="grid gap-2">
                <Label htmlFor="new-item-discount-value">
                  {newDiscountType === 'Percentage' ? 'Rabat (%)' : 'Rabat (PLN dla całej pozycji)'}
                </Label>
                <Input
                  id="new-item-discount-value"
                  type="number"
                  min={newDiscountType === 'Percentage' ? 1 : 0}
                  max={newDiscountType === 'Percentage' ? 100 : undefined}
                  step={newDiscountType === 'Percentage' ? 0.1 : 0.01}
                  value={newDiscountValue}
                  onChange={(event) => setNewDiscountValue(event.target.value)}
                />
              </div>
            ) : null}
          </div>
          {addMutation.isError &&
          isApiProblemError(addMutation.error) &&
          isApiErrorCode(addMutation.error, API_ERROR_CODES.orderItemDuplicate) ? (
            <Alert>
              <AlertTitle>Produkt już jest w zamówieniu</AlertTitle>
              <AlertDescription>
                Zmień ilość istniejącej pozycji zamiast dodawać duplikat.
              </AlertDescription>
            </Alert>
          ) : null}
        </div>
      ) : null}
    </div>
  )
}
