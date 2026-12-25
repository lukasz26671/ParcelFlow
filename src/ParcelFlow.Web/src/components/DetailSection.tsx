export function DetailSection({ title, children }: { title: string; children: React.ReactNode }) {
  return (
    <section className="border-border grid gap-2 border-t pt-3">
      <h3 className="text-sm font-medium">{title}</h3>
      <dl className="grid gap-1.5">{children}</dl>
    </section>
  )
}
