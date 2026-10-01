import type { Facets } from "@/types/vehicle"
import type { SearchFilters } from "@/lib/search"

const sorts = [
  ["relevance", "Relevance"],
  ["price-asc", "Price: low to high"],
  ["price-desc", "Price: high to low"],
  ["mileage-asc", "Mileage: low to high"],
  ["newest", "Newest year"],
  ["updated", "Recently observed"],
  ["reduction", "Largest price reduction"],
  ["median", "Closest to market median"],
] as const

export function Filters({
  facets,
  value,
  onChange,
}: {
  facets?: Facets
  value: SearchFilters
  onChange: (next: SearchFilters) => void
}) {
  function set(key: keyof SearchFilters, next: string) {
    onChange({ ...value, [key]: next, page: "1" })
  }

  return (
    <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
      <Select label="Make" value={value.make} onChange={(next) => set("make", next)} options={facets?.makes} />
      <Field label="Model" value={value.model} onChange={(next) => set("model", next)} placeholder="320i" />
      <Field label="Min price" value={value.minPrice} onChange={(next) => set("minPrice", next)} inputMode="numeric" />
      <Field label="Max price" value={value.maxPrice} onChange={(next) => set("maxPrice", next)} inputMode="numeric" />
      <Field label="Min year" value={value.minYear} onChange={(next) => set("minYear", next)} inputMode="numeric" />
      <Field label="Max mileage" value={value.maxMileage} onChange={(next) => set("maxMileage", next)} inputMode="numeric" />
      <Select label="Fuel" value={value.fuel} onChange={(next) => set("fuel", next)} options={facets?.fuels} />
      <Select label="Transmission" value={value.transmission} onChange={(next) => set("transmission", next)} options={facets?.transmissions} />
      <Select label="Body" value={value.bodyType} onChange={(next) => set("bodyType", next)} options={facets?.bodyTypes} />
      <Select label="Location" value={value.location} onChange={(next) => set("location", next)} options={facets?.locations} />
      <Select label="Source" value={value.source} onChange={(next) => set("source", next)} options={facets?.sources} />
      <label className="block text-xs text-[#6f675e]">
        Sort
        <select
          className="mt-1 w-full border border-[#cfc8bc] bg-white px-2 py-2 text-sm text-[#1c1917]"
          value={value.sort}
          onChange={(event) => set("sort", event.target.value)}
        >
          {sorts.map(([id, label]) => (
            <option key={id} value={id}>
              {label}
            </option>
          ))}
        </select>
      </label>
    </div>
  )
}

function Field({
  label,
  value,
  onChange,
  placeholder,
  inputMode,
}: {
  label: string
  value: string
  onChange: (value: string) => void
  placeholder?: string
  inputMode?: "numeric" | "text"
}) {
  return (
    <label className="block text-xs text-[#6f675e]">
      {label}
      <input
        className="mt-1 w-full border border-[#cfc8bc] bg-white px-2 py-2 text-sm text-[#1c1917]"
        value={value}
        placeholder={placeholder}
        inputMode={inputMode}
        onChange={(event) => onChange(event.target.value)}
      />
    </label>
  )
}

function Select({
  label,
  value,
  onChange,
  options,
}: {
  label: string
  value: string
  onChange: (value: string) => void
  options?: string[]
}) {
  return (
    <label className="block text-xs text-[#6f675e]">
      {label}
      <select
        className="mt-1 w-full border border-[#cfc8bc] bg-white px-2 py-2 text-sm text-[#1c1917]"
        value={value}
        onChange={(event) => onChange(event.target.value)}
      >
        <option value="">Any</option>
        {(options ?? []).map((option) => (
          <option key={option} value={option}>
            {option}
          </option>
        ))}
      </select>
    </label>
  )
}
