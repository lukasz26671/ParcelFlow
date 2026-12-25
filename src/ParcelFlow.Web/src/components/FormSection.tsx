/** Dialog form group: title in a side column on wide screens, fields beside it. */
export function FormSection({ title, children }: { title: string; children: React.ReactNode }) {
  return (
    <section className="grid gap-3 py-4 first:pt-0 last:pb-0 sm:grid-cols-[8rem_minmax(0,1fr)] sm:gap-4">
      <h3 className="text-sm font-medium">{title}</h3>
      <div className="grid gap-3">{children}</div>
    </section>
  )
}
