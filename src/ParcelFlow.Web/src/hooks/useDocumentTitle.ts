import { useEffect } from 'react'

const APP_NAME = 'ParcelFlow'

export function useDocumentTitle(title: string) {
  useEffect(() => {
    document.title = title && title !== APP_NAME ? `${title} · ${APP_NAME}` : APP_NAME
    return () => {
      document.title = APP_NAME
    }
  }, [title])
}
