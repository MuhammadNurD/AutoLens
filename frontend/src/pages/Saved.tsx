import { useState } from "react"
import { Link } from "react-router"
import { useQuery } from "@tanstack/react-query"
import { Header } from "@/components/Header"
import { VehicleCard } from "@/components/VehicleCard"
import { getJson } from "@/lib/api"
import { removeSearch, savedSearches, savedVehicleIds } from "@/lib/saved"
import type { VehicleDetail } from "@/types/vehicle"

export function Saved() {
  const [searches, setSearches] = useState(() => savedSearches())
  const ids = savedVehicleIds()
  const vehicles = useQuery({
    queryKey: ["saved", ids.join(",")],
    queryFn: async () => {
      const details = await Promise.all(ids.map((id) => getJson<VehicleDetail>(`/api/vehicles/${id}`)))
      return details.map((detail) => detail.comparables[0] ? { ...detail, card: detail } : detail)
    },
    enabled: ids.length > 0,
  })

  return (
    <div className="min-h-svh bg-[#f3f0ea] text-[#1c1917]">
      <Header />
      <main className="mx-auto max-w-6xl px-4 py-6">
        <h1 className="text-xl font-medium tracking-tight">Saved</h1>
        <p className="mt-1 text-sm text-[#6f675e]">Stored in this browser. Price alerts need an account, which is not built yet.</p>

        <section className="mt-6">
          <h2 className="text-sm font-medium">Searches</h2>
          {searches.length === 0 ? <p className="mt-2 text-sm text-[#6f675e]">No saved searches.</p> : null}
          <ul className="mt-2 divide-y divide-[#e4dfd6] border-y border-[#e4dfd6]">
            {searches.map((search) => (
              <li key={search.id} className="flex items-center justify-between gap-3 py-3 text-sm">
                <Link to={`/vehicles?${search.query}`}>{search.name}</Link>
                <button
                  className="text-[#6f675e]"
                  onClick={() => setSearches(removeSearch(search.id))}
                >
                  Remove
                </button>
              </li>
            ))}
          </ul>
        </section>

        <section className="mt-8">
          <h2 className="text-sm font-medium">Vehicles</h2>
          {ids.length === 0 ? <p className="mt-2 text-sm text-[#6f675e]">No saved vehicles.</p> : null}
          {vehicles.data?.map((detail) => (
            <VehicleCard
              key={detail.id}
              vehicle={{
                id: detail.id,
                make: detail.make,
                model: detail.model,
                variant: detail.variant,
                year: detail.year,
                mileage: detail.mileage,
                fuelType: detail.fuelType,
                transmission: detail.transmission,
                bodyType: detail.bodyType,
                colour: detail.colour,
                price: detail.price,
                previousPrice: detail.primary.previousPrice,
                location: detail.primary.location,
                dealer: detail.primary.dealer,
                source: detail.primary.source,
                imageUrl: detail.imageUrl,
                sourceCount: detail.listings.length,
                firstObserved: detail.firstObserved,
                priceReduction: null,
                market: detail.market,
              }}
            />
          ))}
        </section>
      </main>
    </div>
  )
}
