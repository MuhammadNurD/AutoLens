export type SearchFilters = {
  make: string
  model: string
  variant: string
  minPrice: string
  maxPrice: string
  minYear: string
  maxYear: string
  maxMileage: string
  fuel: string
  transmission: string
  bodyType: string
  location: string
  source: string
  dealer: string
  sort: string
  page: string
}

export const emptyFilters: SearchFilters = {
  make: "",
  model: "",
  variant: "",
  minPrice: "",
  maxPrice: "",
  minYear: "",
  maxYear: "",
  maxMileage: "",
  fuel: "",
  transmission: "",
  bodyType: "",
  location: "",
  source: "",
  dealer: "",
  sort: "relevance",
  page: "1",
}

export function filtersFromParams(params: URLSearchParams): SearchFilters {
  const next = { ...emptyFilters }
  for (const key of Object.keys(emptyFilters) as (keyof SearchFilters)[]) {
    const value = params.get(key)
    if (value) next[key] = value
  }
  return next
}

export function paramsFromFilters(filters: SearchFilters) {
  const params = new URLSearchParams()
  for (const [key, value] of Object.entries(filters)) {
    if (!value) continue
    if (key === "sort" && value === "relevance") continue
    if (key === "page" && value === "1") continue
    params.set(key, value)
  }
  return params
}
