export function formatMoney(value: number): string {
  return new Intl.NumberFormat('es-SV', { style: 'currency', currency: 'USD' }).format(value)
}

export function formatDate(value: string): string {
  return new Date(value).toLocaleDateString('es-SV', { year: 'numeric', month: 'short', day: 'numeric' })
}

export function formatDateTime(value: string): string {
  return new Date(value).toLocaleString('es-SV', { dateStyle: 'medium', timeStyle: 'short' })
}

export function todayIso(): string {
  return new Date().toISOString().slice(0, 10)
}

export function daysAgoIso(days: number): string {
  const d = new Date()
  d.setDate(d.getDate() - days)
  return d.toISOString().slice(0, 10)
}
