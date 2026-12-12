export function openBlobInNewTab(blob: Blob): string {
  const objectUrl = URL.createObjectURL(blob)
  window.open(objectUrl, '_blank', 'noopener,noreferrer')
  window.setTimeout(() => URL.revokeObjectURL(objectUrl), 60_000)
  return objectUrl
}

export function downloadBlob(blob: Blob, fileName: string) {
  const objectUrl = URL.createObjectURL(blob)
  const anchor = document.createElement('a')
  anchor.href = objectUrl
  anchor.download = fileName
  anchor.click()
  window.setTimeout(() => URL.revokeObjectURL(objectUrl), 30_000)
}

export async function printBlob(blob: Blob) {
  const objectUrl = URL.createObjectURL(blob)
  const frame = document.createElement('iframe')
  frame.style.position = 'fixed'
  frame.style.right = '0'
  frame.style.bottom = '0'
  frame.style.width = '0'
  frame.style.height = '0'
  frame.style.border = '0'
  frame.src = objectUrl
  document.body.appendChild(frame)

  await new Promise<void>((resolve, reject) => {
    frame.onload = () => {
      try {
        frame.contentWindow?.focus()
        frame.contentWindow?.print()
        resolve()
      } catch (error) {
        reject(error)
      } finally {
        window.setTimeout(() => {
          frame.remove()
          URL.revokeObjectURL(objectUrl)
        }, 1000)
      }
    }
    frame.onerror = () => reject(new Error('Nie udało się załadować etykiety do druku.'))
  })
}
