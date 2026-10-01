import { useQuery } from "@tanstack/react-query"
import { Link, useSearchParams } from "react-router"
import { Header } from "@/components/Header"
import { getJson } from "@/lib/api"
import { formatKm, formatPrice, title } from "@/lib/format"
import type { VehicleDetail } from "@/types/vehicle"

const rows: { label: string; value: (car: VehicleDetail) => string }[] = [
  { label: "Year", value: (car) => String(car.year ?? "Not listed") },
  { label: "Price", value: (car) => formatPrice(car.price) },
  { label: "Mileage", value: (car) => formatKm(car.mileage) ?? "Not listed" },
  { label: "Transmission", value: (car) => car.transmission ?? "Not listed" },
  { label: "Fuel", value: (car) => car.fuelType ?? "Not listed" },
  { label: "Body", value: (car) => car.bodyType ?? "Not listed" },
  { label: "Market median", value: (car) => (car.market ? formatPrice(car.market.median) : "Not enough comparables") },
  { label: "Vs median", value: (car) => (car.market ? `${car.market.differencePercent}%` : "Not enough comparables") },
]

export function Compare() {
  const [params] = useSearchParams()
  const ids = params.get("ids") ?? ""
  const cars = useQuery({
    queryKey: ["compare", ids],
    queryFn: () => getJson<VehicleDetail[]>(`/api/vehicles/compare?ids=${ids}`),
    enabled: ids.split(",").filter(Boolean).length >= 2,
  })

  return (
    <div className="min-h-svh bg-[#f3f0ea] text-[#1c1917]">
      <Header />
      <main className="mx-auto max-w-6xl px-4 py-6">
        <h1 className="text-xl font-medium tracking-tight">Compare</h1>
        <p className="mt-1 max-w-xl text-sm text-[#5c564e]">
          Figures from current listings and comparable asking prices. This does not recommend a car.
        </p>
        {cars.isError ? <p className="mt-6 text-sm text-[#9a3412]">Choose two or three cars from the results.</p> : null}
        {cars.data ? (
          <div className="mt-6 overflow-x-auto">
            <table className="w-full min-w-[36rem] border-collapse text-sm">
              <thead>
                <tr className="border-b border-[#d9d3c8] text-left">
                  <th className="py-2 pr-4 font-normal text-[#6f675e]" />
                  {cars.data.map((car) => (
                    <th key={car.id} className="px-3 py-2 font-medium">
                      <Link to={`/vehicles/${car.id}`}>{title(car)}</Link>
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {rows.map((row) => (
                  <tr key={row.label} className="border-b border-[#e4dfd6]">
                    <th className="py-2 pr-4 text-left font-normal text-[#6f675e]">{row.label}</th>
                    {cars.data.map((car) => (
                      <td key={car.id} className="px-3 py-2">{row.value(car)}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : null}
      </main>
    </div>
  )
}
