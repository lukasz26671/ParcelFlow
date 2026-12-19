import { Link } from '@tanstack/react-router'
import { ArrowLeft, ShieldOff } from 'lucide-react'
import { ErrorPageTemplate } from '@/components/ErrorPageTemplate'
import { Button } from '@/components/ui/button'
import { useSession } from '@/features/session/SessionProvider'
import { defaultLandingPath } from '@/features/session/workspace-config'

export function AccessDeniedPage() {
  const { session } = useSession()
  const home = defaultLandingPath(session?.permissions ?? [])

  return (
    <ErrorPageTemplate
      code="403"
      icon={<ShieldOff />}
      title="Brak dostępu do tego widoku"
      description={
        <p>
          {session?.displayName ? (
            <>
              Zalogowane konto{' '}
              <span className="text-foreground font-medium">
                {session.displayName}
                {session.jobTitle ? ` · ${session.jobTitle}` : ''}
              </span>{' '}
              nie ma uprawnień do otwarcia tej strony.
            </>
          ) : (
            'Twoje konto nie ma uprawnień do otwarcia tej strony.'
          )}{' '}
          Jeśli potrzebujesz dostępu, skontaktuj się z administratorem albo przejdź na swoje
          stanowisko.
        </p>
      }
      actions={
        <>
          <Button asChild size="lg">
            <Link to={home}>
              <ArrowLeft className="size-4" />
              Wróć na swoje stanowisko
            </Link>
          </Button>
          <Button asChild variant="outline" size="lg">
            <Link to="/work">Wybierz inne stanowisko</Link>
          </Button>
        </>
      }
    />
  )
}
