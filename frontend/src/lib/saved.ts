const vehiclesKey = "forecourt.saved"
const searchesKey = "forecourt.searches"

export type SavedSearch = {
  id: string
  name: string
  query: string
}

function read<T>(key: string, fallback: T): T {
  try {
    const raw = localStorage.getItem(key)
    return raw ? (JSON.parse(raw) as T) : fallback
  } catch {
    return fallback
  }
}

export function savedVehicleIds() {
  return read<string[]>(vehiclesKey, [])
}

export function toggleSavedVehicle(id: string) {
  const current = savedVehicleIds()
  const next = current.includes(id) ? current.filter((item) => item !== id) : [id, ...current]
  localStorage.setItem(vehiclesKey, JSON.stringify(next))
  return next
}

export function savedSearches() {
  return read<SavedSearch[]>(searchesKey, [])
}

export function saveSearch(name: string, query: string) {
  const next = [{ id: crypto.randomUUID(), name, query }, ...savedSearches()]
  localStorage.setItem(searchesKey, JSON.stringify(next))
  return next
}

export function removeSearch(id: string) {
  const next = savedSearches().filter((item) => item.id !== id)
  localStorage.setItem(searchesKey, JSON.stringify(next))
  return next
}
