import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Plus, Trash2 } from 'lucide-react'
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
  removeOrderItem,
  updateOrderItem,
} from '@/features/orders/api'
import type { OrderItem } from '@/features/orders/types'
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
    mutationFn: () =>
      addOrderItem(orderId, { productId: newProductId, quantity: Number(newQuantity) }),
    meta: { suppressGlobalError: true },
    onSuccess: async () => {
      toast.success('Dodano pozycję')
      setNewProductId('')
      setNewQuantity(1)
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

  const isBusy = addMutation.isPending || updateMutation.isPending || removeMutation.isPending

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
            <TableHead>Produkt</TableHead>
            <TableHead>Ilość</TableHead>
            <TableHead className="text-right">Wartość</TableHead>
            {canEdit ? <TableHead className="w-28" /> : null}
          </TableRow>
        </TableHeader>
        <TableBody>
          {items.map((item) => {
            const draftQty = qtyDrafts[item.id] ?? item.quantity
            const qtyDirty = draftQty !== item.quantity
            return (
              <TableRow key={item.id}>
                <TableCell>
                  <div>{item.productName}</div>
                  <div className="text-muted-foreground text-xs tabular-nums">{item.productSku}</div>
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
                !newProductId || newQuantity < 1 || isBusy || addProductOptions.length === 0
              }
              onClick={() => addMutation.mutate()}
            >
              <Plus className="size-4" />
              Dodaj
            </Button>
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