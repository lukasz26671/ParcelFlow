import { Copy } from 'lucide-react'
import { toast } from 'sonner'
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from '@/components/ui/alert-dialog'
import { Button } from '@/components/ui/button'
import type { ApiProblemDetails } from '@/lib/api/types'

type ErrorDiagnosticsDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  problem: ApiProblemDetails | null
}

export function ErrorDiagnosticsDialog({
  open,
  onOpenChange,
  problem,
}: ErrorDiagnosticsDialogProps) {
  if (!problem) {
    return null
  }

  const copyTraceId = async () => {
    if (!problem.traceId) {
      toast.message('Brak identyfikatora śledzenia do skopiowania.')
      return
    }

    await navigator.clipboard.writeText(problem.traceId)
    toast.success('Skopiowano identyfikator śledzenia.')
  }

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>Szczegóły błędu</AlertDialogTitle>
          <AlertDialogDescription>
            Bezpieczne informacje diagnostyczne do przekazania wsparciu technicznemu.
          </AlertDialogDescription>
        </AlertDialogHeader>
        <dl className="grid gap-3 text-sm">
          <div>
            <dt className="text-muted-foreground">Status HTTP</dt>
            <dd className="font-medium">{problem.status ?? '-'}</dd>
          </div>
          <div>
            <dt className="text-muted-foreground">Kod błędu</dt>
            <dd className="font-mono text-xs">{problem.code ?? '-'}</dd>
          </div>
          <div>
            <dt className="text-muted-foreground">Identyfikator śledzenia</dt>
            <dd className="flex items-center gap-2 font-mono text-xs break-all">
              <span>{problem.traceId ?? '-'}</span>
              {problem.traceId ? (
                <Button type="button" size="icon-sm" variant="ghost" onClick={copyTraceId}>
                  <Copy className="size-3.5" />
                  <span className="sr-only">Kopiuj identyfikator śledzenia</span>
                </Button>
              ) : null}
            </dd>
          </div>
          <div>
            <dt className="text-muted-foreground">Ścieżka</dt>
            <dd className="font-mono text-xs break-all">{problem.instance ?? '-'}</dd>
          </div>
          <div>
            <dt className="text-muted-foreground">Opis</dt>
            <dd>{problem.detail ?? problem.title ?? '-'}</dd>
          </div>
        </dl>
        <AlertDialogFooter>
          <AlertDialogCancel>Zamknij</AlertDialogCancel>
          <AlertDialogAction onClick={copyTraceId}>Kopiuj ślad</AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  )
}
