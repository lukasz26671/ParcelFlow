const RESTORE_KEY = 'parcelflow.hwv.restore-path'

/** MAUI HybridWebView serves packaged assets from a virtual host (not a real SPA server). */
export function isHybridWebView(): boolean {
  if (typeof window === 'undefined') return false
  const host = window.location.hostname
  return host === '0.0.0.1' || host === '0.0.0.0'
}

/**
 * Deep paths like /settings are only in the History API - a hard reload 404s.
 * Bounce through index.html and restore the path after React boots.
 */
export function softHybridReload(): void {
  if (!isHybridWebView()) {
    window.location.reload()
    return
  }

  const { pathname, search, hash } = window.location
  if (pathname !== '/' && pathname !== '/index.html') {
    sessionStorage.setItem(RESTORE_KEY, `${pathname}${search}${hash}`)
  }
  window.location.replace(`${window.location.origin}/index.html`)
}

export function consumeRestoredPath(): string | null {
  const raw = sessionStorage.getItem(RESTORE_KEY)
  if (!raw) return null
  sessionStorage.removeItem(RESTORE_KEY)
  if (raw.startsWith('/index.html')) {
    const rest = raw.slice('/index.html'.length)
    return rest.length > 0 ? rest : '/'
  }
  return raw
}

/** Intercept F5 / Ctrl+R so WebView2 does not request a missing deep path. */
export function installHybridSpaGuards(): void {
  if (!isHybridWebView()) return

  window.addEventListener('keydown', (event) => {
    const refresh =
      event.key === 'F5' ||
      ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'r' && !event.shiftKey)
    if (!refresh) return
    event.preventDefault()
    softHybridReload()
  })
}
