import { Link } from '@tanstack/react-router'
import { ShieldOff } from 'lucide-react'
import { PageHeader } from '@/components/PageHeader'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { useSession } from '@/features/session/SessionProvider'
import { defaultLandingPath } from '@/features/session/workspace-config'

export function AccessDeniedPage() {
  const { session } = useSession()
  const home = defaultLandingPath(session?.permissions ?? [])

  return (
    <div className="mx-auto grid w-full max-w-lg gap-6">
      <PageHeader title="Brak dostępu" description="Ta strona wymaga innego uprawnienia." />
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <ShieldOff className="size-5" />
            403 - zabronione
          </CardTitle>
          <CardDescription>
            Zalogowano jako {session?.displayName ?? '-'}
            {session?.jobTitle ? ` · ${session.jobTitle}` : ''}. API odrzuci tę operację niezależnie
            od menu.
          </CardDescription>
        </CardHeader>
        <CardContent className="flex flex-wrap gap-2">
          <Button asChild>
            <Link to={home}>Przejdź do swojego workspace</Link>
          </Button>
          <Button asChild variant="outline">
            <Link to="/work">Wybierz workspace</Link>
          </Button>
          <Button asChild variant="ghost">
            <Link to="/settings">Ustawienia</Link>
          </Button>
        </CardContent>
      </Card>
    </div>
  )
}
