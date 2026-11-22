import { WorkstationShell } from '@/components/layout/WorkstationShell'
import { PackingPage } from '@/routes/packing-page'

export function PackingWorkstationPage() {
  return (
    <WorkstationShell title="Pakowanie" exitTo="/work">
      <PackingPage mode="workstation" />
    </WorkstationShell>
  )
}
