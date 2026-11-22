const STORAGE_KEY = 'parcelflow.preferences.v1'

export type UiDensity = 'comfortable' | 'compact'
export type ThemePreference = 'light' | 'dark' | 'system'

export type AppPreferences = {
  density: UiDensity
  theme: ThemePreference
  showErrorCodes: boolean
}

const defaults: AppPreferences = {
  density: 'comfortable',
  theme: 'system',
  showErrorCodes: false,
}

export function loadPreferences(): AppPreferences {
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    if (!raw) return { ...defaults }
    return { ...defaults, ...JSON.parse(raw) }
  } catch {
    return { ...defaults }
  }
}

export function savePreferences(prefs: AppPreferences) {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(prefs))
  applyPreferences(prefs)
}

export function applyPreferences(prefs: AppPreferences) {
  document.documentElement.dataset.density = prefs.density
  const root = document.documentElement
  if (prefs.theme === 'system') {
    root.classList.remove('light', 'dark')
    const dark = window.matchMedia('(prefers-color-scheme: dark)').matches
    root.classList.toggle('dark', dark)
  } else {
    root.classList.toggle('dark', prefs.theme === 'dark')
    root.classList.toggle('light', prefs.theme === 'light')
  }
}

/** Keep system theme in sync when preference is `system`. */
export function subscribeSystemTheme(): () => void {
  const media = window.matchMedia('(prefers-color-scheme: dark)')
  const onChange = () => {
    const prefs = loadPreferences()
    if (prefs.theme === 'system') applyPreferences(prefs)
  }
  media.addEventListener('change', onChange)
  return () => media.removeEventListener('change', onChange)
}
