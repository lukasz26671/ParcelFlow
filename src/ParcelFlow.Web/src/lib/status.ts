/** Polish labels for domain status enums returned as English PascalCase from the API. */
const labels: Record<string, string> = {
  // Order
  Received: 'Przyjęte',
  Packing: 'W pakowaniu',
  Packed: 'Spakowane',
  Shipped: 'Wysłane',
  Cancelled: 'Anulowane',
  // Package
  Created: 'Utworzono',
  Sorting: 'Na sortowaniu',
  ReadyForHandover: 'Gotowa do odbioru',
  Exception: 'Incydent',
  // Shipment / events
  HandedOver: 'Przekazana',
  InTransit: 'W drodze',
  Delivered: 'Dostarczona',
  Returned: 'Zwrot',
  // Incident (exception case)
  Open: 'Otwarty',
  InProgress: 'W toku',
  Resolved: 'Zamknięty',
  // Conveyor line
  Offline: 'Wyłączona',
  Idle: 'Bezczynna',
  Running: 'Praca',
  Faulted: 'Awaria',
  // Audit actions (Created/Resolved reuse status keys above)
  Updated: 'Zaktualizowano',
  StatusChanged: 'Zmiana statusu',
  Sorted: 'Posortowano',
  Assigned: 'Przypisano',
  // Simulation run (Idle/Running reuse conveyor keys)
  Paused: 'Wstrzymana',
  Completed: 'Zakończona',
  Failed: 'Błąd',
  Stopped: 'Zatrzymana',
  // Simulation actions / scenarios
  HandOver: 'Przekazanie',
  StartTransit: 'Start transportu',
  Deliver: 'Dostarczenie',
  Return: 'Zwrot',
  RecordTransportProblem: 'Problem w transporcie',
  TransportProblem: 'Problem w transporcie',
}

export function statusLabel(status: string) {
  return labels[status] ?? humanizePascal(status)
}

/** Fallback humanizer for unknown PascalCase / camelCase tokens. */
export function humanizePascal(value: string) {
  const spaced = value
    .replace(/([a-z0-9])([A-Z])/g, '$1 $2')
    .replace(/[_-]+/g, ' ')
    .trim()
  if (!spaced) return value
  return spaced.charAt(0).toUpperCase() + spaced.slice(1)
}

export function statusTone(status: string): 'ok' | 'warn' | 'bad' | 'neutral' {
  const s = status.toLowerCase()
  if (
    s.includes('ship') ||
    s.includes('deliver') ||
    s.includes('packed') ||
    s.includes('resolved') ||
    s.includes('running')
  ) {
    return 'ok'
  }
  if (
    s.includes('cancel') ||
    s.includes('exception') ||
    s.includes('fault') ||
    s.includes('return')
  ) {
    return 'bad'
  }
  if (
    s.includes('pack') ||
    s.includes('transit') ||
    s.includes('received') ||
    s.includes('progress') ||
    s.includes('open') ||
    s.includes('handover') ||
    s.includes('sort') ||
    s.includes('created') ||
    s.includes('idle')
  ) {
    return 'warn'
  }
  return 'neutral'
}
