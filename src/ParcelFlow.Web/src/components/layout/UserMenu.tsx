import {useMemo, useState} from 'react'
import { Link } from '@tanstack/react-router'
import { Check, ChevronsUpDown, Monitor, Moon, Settings, Sun, UserRound, UsersRound } from 'lucide-react'
import { Avatar, AvatarFallback } from '@/components/ui/avatar'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuRadioGroup,
  DropdownMenuRadioItem,
  DropdownMenuSeparator,
  DropdownMenuSub,
  DropdownMenuSubContent,
  DropdownMenuSubTrigger,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { useSession } from '@/features/session/SessionProvider'
import { loadPreferences, savePreferences, type ThemePreference } from '@/lib/preferences'

function initials(name: string) {
  return name
    .split(' ')
    .map((part) => part[0])
    .slice(0, 2)
    .join('')
    .toUpperCase()
}

export type UserMenuProps = {
    fullWidth: boolean,
    dark: boolean,
}

export function UserMenu( props: UserMenuProps = {fullWidth: false, dark: false}) {
  const { session, demoPersonas, personaKey, switchPersona } = useSession()
  const [theme, setTheme] = useState<ThemePreference>(() => loadPreferences().theme)

  const buttonStyling = useMemo(() => {
      const base = `${(!props.dark) ? 'hover:bg-muted' : 'hover:bg-sidebar-accent hover:text-sidebar-accent-foreground'} focus-visible:ring-ring flex items-center gap-2 rounded-lg px-1.5 py-1 outline-none focus-visible:ring-2`;
      return props?.fullWidth ? `${base} w-[100%]` : base;
  }, [props.fullWidth, props.dark]);

  if (!session?.displayName) return null

  const changeTheme = (value: string) => {
    const next = value as ThemePreference
    setTheme(next)
    savePreferences({ ...loadPreferences(), theme: next })
  }

  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <button
          type="button"
          className={buttonStyling}
          aria-label="Menu użytkownika"
        >
          <Avatar className="size-7">
            <AvatarFallback className="bg-primary/10 text-primary text-[11px] font-semibold">
              {initials(session.displayName)}
            </AvatarFallback>
          </Avatar>
          <div className="hidden text-left leading-tight md:block grow">
            <p className="max-w-[10rem] truncate text-xs font-medium">{session.displayName}</p>
            {session.jobTitle ? (
              <p className="text-muted-foreground max-w-[10rem] truncate text-[11px]">
                {session.jobTitle}
              </p>
            ) : null}
          </div>
          <ChevronsUpDown className="text-muted-foreground hidden size-3.5 md:block" />
        </button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="w-60">
        <DropdownMenuLabel className="flex items-center gap-2 font-normal">
          <UserRound className="text-muted-foreground size-4" />
          <div className="min-w-0 leading-tight">
            <p className="truncate text-sm font-medium">{session.displayName}</p>
            <p className="text-muted-foreground truncate text-xs">{session.jobTitle ?? 'Sesja'}</p>
          </div>
        </DropdownMenuLabel>
        <DropdownMenuSeparator />
        <DropdownMenuItem asChild>
          <Link to="/settings">
            <Settings />
            Ustawienia
          </Link>
        </DropdownMenuItem>
        <DropdownMenuSub>
          <DropdownMenuSubTrigger>
            <Sun />
            Motyw
          </DropdownMenuSubTrigger>
          <DropdownMenuSubContent>
            <DropdownMenuRadioGroup value={theme} onValueChange={changeTheme}>
              <DropdownMenuRadioItem value="light">
                <Sun /> Jasny
              </DropdownMenuRadioItem>
              <DropdownMenuRadioItem value="dark">
                <Moon /> Ciemny
              </DropdownMenuRadioItem>
              <DropdownMenuRadioItem value="system">
                <Monitor /> Systemowy
              </DropdownMenuRadioItem>
            </DropdownMenuRadioGroup>
          </DropdownMenuSubContent>
        </DropdownMenuSub>
        {demoPersonas.length > 0 ? (
          <>
            <DropdownMenuSeparator />
            <DropdownMenuSub>
              <DropdownMenuSubTrigger>
                <UsersRound />
                Zmień użytkownika
              </DropdownMenuSubTrigger>
              <DropdownMenuSubContent className="w-64">
                {demoPersonas.map((persona) => (
                  <DropdownMenuItem
                    key={persona.key}
                    onSelect={() => switchPersona(persona.key)}
                    className="justify-between gap-2"
                  >
                    <span className="min-w-0">
                      <span className="block truncate text-sm">{persona.displayName}</span>
                      <span className="text-muted-foreground block truncate text-xs">
                        {persona.jobTitle}
                      </span>
                    </span>
                    {persona.key === personaKey ? <Check className="size-4" /> : null}
                  </DropdownMenuItem>
                ))}
              </DropdownMenuSubContent>
            </DropdownMenuSub>
          </>
        ) : null}
      </DropdownMenuContent>
    </DropdownMenu>
  )
}
