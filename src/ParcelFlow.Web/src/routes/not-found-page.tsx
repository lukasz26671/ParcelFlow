import { Link, useRouterState } from '@tanstack/react-router'
import { ArrowLeft, Compass } from 'lucide-react'
import { ErrorPageTemplate } from '@/components/ErrorPageTemplate'
import { Button } from '@/components/ui/button'
import { useSession } from '@/features/session/SessionProvider'
import { defaultLandingPath } from '@/features/session/workspace-config'

export function NotFoundPage() {
  const { session } = useSession()
  const pathname = useRouterState({ select: (state) => state.location.pathname })
  const home = defaultLandingPath(session?.permissions ?? [])

  return (
    <ErrorPageTemplate
      code="404"
      icon={<Compass />}
      title="Nie znaleziono strony"
      description={
        <p>
          Pod adresem{' '}
          <code className="bg-muted text-foreground rounded px-1.5 py-0.5 text-sm">{pathname}</code>{' '}
          nie ma żadnego widoku. Sprawdź, czy adres nie zawiera literówki, albo wróć do pracy z
          menu.
        </p>
      }
      actions={
        <>
          <Button asChild size="lg">
            <Link to={home}>
              <ArrowLeft className="size-4" />
              Wróć na stronę główną
            </Link>
          </Button>
          <Button asChild variant="outline" size="lg">
            <Link to="/work">Wybierz stanowisko</Link>
          </Button>
        </>
      }
    />
  )
}
