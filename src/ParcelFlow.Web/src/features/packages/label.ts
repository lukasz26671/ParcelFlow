import { apiFetchBlob } from '@/lib/api/client'
import { downloadBlob, openBlobInNewTab, printBlob } from '@/lib/blobs'
import { packageLabelUrl } from './api'

export { downloadBlob, openBlobInNewTab, printBlob }

/** Package label PDF (not a carrier shipping label). */
export async function fetchPackageLabelBlob(packageId: string): Promise<Blob> {
  return apiFetchBlob(packageLabelUrl(packageId), {
    headers: { Accept: 'application/pdf' },
  })
}
