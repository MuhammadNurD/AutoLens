const money = new Intl.NumberFormat("en-ZA", {
  style: "currency",
  currency: "ZAR",
  maximumFractionDigits: 0,
})

const number = new Intl.NumberFormat("en-ZA")

export function formatPrice(value: number | null | undefined) {
  if (value == null) return "Price on request"
  return money.format(value)
}

export function formatKm(value: number | null | undefined) {
  if (value == null) return null
  return `${number.format(value)} km`
}

export function formatObserved(value: string | null | undefined) {
  if (!value) return null
  const date = new Date(value)
  const days = Math.floor((Date.now() - date.getTime()) / 86_400_000)
  const when = days <= 0 ? "today" : days === 1 ? "1 day ago" : `${days} days ago`
  const listed = date.toLocaleDateString("en-ZA", {
    day: "numeric",
    month: "long",
    year: "numeric",
  })
  return { when: `First observed ${when}`, listed }
}

export function title(vehicle: {
  year: number | null
  make: string
  model: string
  variant: string | null
}) {
  return [vehicle.year, vehicle.make, vehicle.model, vehicle.variant]
    .filter(Boolean)
    .join(" ")
}
