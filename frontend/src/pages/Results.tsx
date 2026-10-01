import { useState } from "react"
import { useQuery } from "@tanstack/react-query"
import { Link, useSearchParams } from "react-router"
import { AnimatePresence, motion } from "motion/react"
import { Filters } from "@/components/Filters"
import { Header } from "@/components/Header"
import { VehicleCard } from "@/components/VehicleCard"
import { Button } from "@/components/ui/button"
import { getJson } from "@/lib/api"
import { filtersFromParams, paramsFromFilters } from "@/lib/search"
import { saveSearch } from "@/lib/saved"
import type { Facets, SearchResult } from "@/types/vehicle"

export function Results() {
  const [params, setParams] = useSearchParams()
  const filters = filtersFromParams(params)
  const [open, setOpen] = useState(false)
  const [name, setName] = useState("")
  const [compare, setCompare] = useState<string[]>([])

  const queryString = params.toString()
  const results = useQuery({
    queryKey: ["vehicles", queryString],
    queryFn: () => getJson<SearchResult>(`/api/vehicles?${queryString}`),
  })
  const facets = useQuery({
    queryKey: ["facets"],
    queryFn: () => getJson<Facets>("/api/vehicles/facets"),
  })

  function apply(next: typeof filters) {
    setParams(paramsFromFilters(next))
  }

  const page = Number(filters.page || "1")

  return (
    <div className="min-h-svh bg-[#f3f0ea] text-[#1c1917]">
      <Header />
      <main className="mx-auto max-w-6xl px-4 py-6">
        <div className="flex items-end justify-between gap-4">
          <div>
            <h1 className="text-xl font-medium tracking-tight">Cars</h1>
            <p className="mt-1 text-sm text-[#6f675e]">
              {results.data ? `${results.data.total} cars` : results.isPending ? "Searching" : "No results yet"}
            </p>
          </div>
          <Button variant="outline" size="sm" className="rounded-sm border-[#cfc8bc] lg:hidden" onClick={() => setOpen((value) => !value)}>
            Filters
          </Button>
        </div>

        <div className="mt-4 hidden lg:block">
          <Filters facets={facets.data} value={filters} onChange={apply} />
        </div>
        <AnimatePresence>
          {open ? (
            <motion.div
              initial={{ height: 0, opacity: 0 }}
              animate={{ height: "auto", opacity: 1 }}
              exit={{ height: 0, opacity: 0 }}
              className="mt-4 overflow-hidden lg:hidden"
            >
              <Filters facets={facets.data} value={filters} onChange={apply} />
            </motion.div>
          ) : null}
        </AnimatePresence>

        <form
          className="mt-4 flex gap-2"
          onSubmit={(event) => {
            event.preventDefault()
            if (!name.trim()) return
            saveSearch(name.trim(), queryString)
            setName("")
          }}
        >
          <input
            className="w-full max-w-xs border border-[#cfc8bc] bg-white px-2 py-2 text-sm"
            placeholder="Name this search"
            value={name}
            onChange={(event) => setName(event.target.value)}
          />
          <Button type="submit" variant="outline" className="rounded-sm border-[#cfc8bc]">
            Save search
          </Button>
        </form>

        {results.isError ? (
          <p className="mt-8 text-sm text-[#9a3412]">The catalogue could not be loaded.</p>
        ) : null}
        {results.data?.items.length === 0 ? (
          <p className="mt-8 text-sm text-[#5c564e]">Nothing matches these filters.</p>
        ) : null}

        {compare.length > 0 ? (
          <p className="mt-4 text-sm">
            {compare.length} selected.{" "}
            {compare.length >= 2 ? (
              <Link to={`/compare?ids=${compare.slice(0, 3).join(",")}`} className="text-[#8a4b2f]">
                Compare
              </Link>
            ) : (
              <span className="text-[#6f675e]">Select one more to compare.</span>
            )}
          </p>
        ) : null}

        <div className="mt-2">
          {results.data?.items.map((vehicle, index) => (
            <div key={vehicle.id} className="grid grid-cols-[1.5rem_1fr] gap-2">
              <input
                type="checkbox"
                className="mt-6"
                checked={compare.includes(vehicle.id)}
                onChange={() =>
                  setCompare((current) =>
                    current.includes(vehicle.id)
                      ? current.filter((id) => id !== vehicle.id)
                      : current.length >= 3
                        ? current
                        : [...current, vehicle.id],
                  )
                }
                aria-label={`Compare ${vehicle.make} ${vehicle.model}`}
              />
              <VehicleCard vehicle={vehicle} index={index} />
            </div>
          ))}
        </div>

        {results.data && results.data.total > results.data.pageSize ? (
          <div className="mt-4 flex items-center gap-3 text-sm">
            <Button
              variant="outline"
              className="rounded-sm border-[#cfc8bc]"
              disabled={page <= 1}
              onClick={() => apply({ ...filters, page: String(page - 1) })}
            >
              Previous
            </Button>
            <span className="text-[#6f675e]">Page {results.data.page}</span>
            <Button
              variant="outline"
              className="rounded-sm border-[#cfc8bc]"
              disabled={page * results.data.pageSize >= results.data.total}
              onClick={() => apply({ ...filters, page: String(page + 1) })}
            >
              Next
            </Button>
          </div>
        ) : null}
      </main>
    </div>
  )
}
