import { useState } from 'react'
import { Download, Eye, Printer, RotateCcw } from 'lucide-react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import {
  downloadBlob,
  fetchPackageLabelBlob,
  printBlob,
} from '@/features/packages/label'
import { useSession } from '@/features/session/SessionProvider'
import { Permissions } from '@/features/session/types'
import { isApiProblemError } from '@/lib/api/errors'
import { cn } from '@/lib/utils'

type PackageLabelActionsProps = {
  packageId: string
  packageNumber: string
  className?: string
  compact?: boolean
}

type BusyAction = 'preview' | 'download' | 'print' | 'reprint' | null

export function PackageLabelActions({
  packageId,
  packageNumber,
  className,
  compact,
}: PackageLabelActionsProps) {
  const { hasPermission } = useSession()
  const [busy, setBusy] = useState<BusyAction>(null)
  const [previewUrl, setPreviewUrl] = useState<string | null>(null)
  const [error, setError] = useState<string | null>(null)

  if (!hasPermission(Permissions.PackagesLabelPrint)) return null

  async function run(action: Exclude<BusyAction, null>, work: (blob: Blob) => Promise<void> | void) {
    setBusy(action)
    setError(null)
    try {
      const blob = await fetchPackageLabelBlob(packageId)
      await work(blob)
      if (action === 'download') toast.success(`Pobrano etykietę ${packageNumber}`)
      if (action === 'print' || action === 'reprint') {
        toast.success(action === 'reprint' ? `Ponowny druk ${packageNumber}` : `Druk ${packageNumber}`)
      }
    } catch (err) {
      const message = isApiProblemError(err)
        ? (err.problem.detail ?? err.message)
        : err instanceof Error
          ? err.message
          : 'Nie udało się przygotować etykiety PDF.'
      setError(message)
      toast.error(message)
    } finally {
      setBusy(null)
    }
  }

  function closePreview() {
    if (previewUrl) URL.revokeObjectURL(previewUrl)
    setPreviewUrl(null)
  }

  return (
    <div className={cn('grid gap-2', className)}>
      <div className={cn('flex flex-wrap gap-2', compact && 'gap-1.5')}>
        <Button
          type="button"
          size={compact ? 'sm' : 'sm'}
          variant="outline"
          disabled={busy !== null}
          onClick={() =>
            void run('preview', (blob) => {
              const url = URL.createObjectURL(blob)
              setPreviewUrl((previous) => {
                if (previous) URL.revokeObjectURL(previous)
                return url
              })
            })
          }
        >
          <Eye className="size-4" />
          {busy === 'preview' ? 'Podgląd…' : 'Podgląd'}
        </Button>
        <Button
          type="button"
          size="sm"
          variant="outline"
          disabled={busy !== null}
          onClick={() =>
            void run('download', (blob) => downloadBlob(blob, `${packageNumber}-label.pdf`))
          }
        >
          <Download className="size-4" />
          {busy === 'download' ? 'Pobieranie…' : 'Pobierz'}
        </Button>
        <Button
          type="button"
          size="sm"
          disabled={busy !== null}
          onClick={() => void run('print', (blob) => printBlob(blob))}
        >
          <Printer className="size-4" />
          {busy === 'print' ? 'Druk…' : 'Drukuj'}
        </Button>
        <Button
          type="button"
          size="sm"
          variant="ghost"
          disabled={busy !== null}
          onClick={() => void run('reprint', (blob) => printBlob(blob))}
        >
          <RotateCcw className="size-4" />
          {busy === 'reprint' ? 'Ponowny druk…' : 'Ponowny druk'}
        </Button>
      </div>
      <p className="text-muted-foreground text-[11px] leading-snug">
        Etykieta paczki ParcelFlow (PDF + QR). To nie jest etykieta przewoźnika.
      </p>
      {error ? (
        <Alert variant="destructive">
          <AlertTitle>Etykieta niedostępna</AlertTitle>
          <AlertDescription>{error}</AlertDescription>
        </Alert>
      ) : null}

      <Dialog open={!!previewUrl} onOpenChange={(open) => !open && closePreview()}>
        <DialogContent className="flex max-h-[90vh] w-[calc(100%-2rem)] flex-col gap-3 sm:max-w-4xl">
          <DialogHeader>
            <DialogTitle>Podgląd etykiety {packageNumber}</DialogTitle>
            <DialogDescription>
              Etykieta operacyjna ParcelFlow. Możesz otworzyć PDF w nowej karcie lub wydrukować.
            </DialogDescription>
          </DialogHeader>
          {previewUrl ? (
            <iframe
              title={`Etykieta ${packageNumber}`}
              src={previewUrl}
              className="bg-muted min-h-[70vh] w-full rounded-lg border"
            />
          ) : null}
          <div className="flex flex-wrap gap-2">
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={() => previewUrl && window.open(previewUrl, '_blank', 'noopener,noreferrer')}
            >
              Otwórz w karcie
            </Button>
            <Button
              type="button"
              size="sm"
              disabled={busy !== null}
              onClick={() => void run('print', (blob) => printBlob(blob))}
            >
              <Printer className="size-4" />
              Drukuj
            </Button>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  )
}
