import { useQuery } from "@tanstack/react-query"
import { Link, useParams } from "react-router"
import { Header } from "@/components/Header"
import { VehicleCard } from "@/components/VehicleCard"
import { Button } from "@/components/ui/button"
import { getJson } from "@/lib/api"
import { formatKm, formatObserved, formatPrice, title } from "@/lib/format"
import { savedVehicleIds, toggleSavedVehicle } from "@/lib/saved"
import { useState } from "react"
import type { VehicleDetail } from "@/types/vehicle"

export function Detail() {
  const { id } = useParams()
  const [saved, setSaved] = useState(() => (id ? savedVehicleIds().includes(id) : false))
  const vehicle = useQuery({
    queryKey: ["vehicle", id],
    queryFn: () => getJson<VehicleDetail>(`/api/vehicles/${id}`),
    enabled: Boolean(id),
  })

  const data = vehicle.data
  const observed = formatObserved(data?.firstObserved)

  return (
    <div className="min-h-svh bg-[#f3f0ea] text-[#1c1917]">
      <Header />
      <main className="mx-auto max-w-6xl px-4 py-6">
        <Link to="/vehicles" className="text-sm text-[#6f675e]">
          Back to results
        </Link>
        {vehicle.isPending ? <p className="mt-6 text-sm">Loading</p> : null}
        {vehicle.isError ? <p className="mt-6 text-sm text-[#9a3412]">This car could not be loaded.</p> : null}
        {data ? (
          <div className="mt-4 grid gap-8 lg:grid-cols-[1.1fr_0.9fr]">
            <div>
              <div className="aspect-[16/10] bg-[#e7e1d6]">
                {data.imageUrl ? <img src={data.imageUrl} alt="" className="h-full w-full object-cover" /> : null}
              </div>
              <h1 className="mt-4 text-2xl font-medium tracking-tight">{title(data)}</h1>
              <p className="mt-1 text-2xl">{formatPrice(data.price)}</p>
              <p className="mt-2 text-sm text-[#5c564e]">
                {[formatKm(data.mileage), data.transmission, data.fuelType, data.primary.location]
                  .filter(Boolean)
                  .join(" · ")}
              </p>
              {observed ? (
                <p className="mt-2 text-sm text-[#6f675e]">
                  {observed.when}. First observed on {observed.listed}. That is when Forecourt recorded the listing, which may be later than the dealer first published it.
                </p>
              ) : null}
              <div className="mt-4 flex flex-wrap gap-2">
                <Button
                  variant="outline"
                  className="rounded-sm border-[#cfc8bc]"
                  onClick={() => id && setSaved(toggleSavedVehicle(id).includes(id))}
                >
                  {saved ? "Saved" : "Save vehicle"}
                </Button>
                {data.primary.sourceUrl ? (
                  <a href={data.primary.sourceUrl} className="inline-flex h-8 items-center bg-[#1c1917] px-3 text-sm text-[#f3f0ea]">
                    View original listing
                  </a>
                ) : null}
              </div>

              <section className="mt-8 border-t border-[#d9d3c8] pt-4">
                <h2 className="text-sm font-medium">Market position</h2>
                {data.market ? (
                  <>
                    <p className="mt-2 text-sm">{data.market.summary}</p>
                    <p className="mt-2 text-sm text-[#5c564e]">
                      Median {formatPrice(data.market.median)} across {data.market.sampleSize} comparable listings. Average {formatPrice(data.market.average)}. Range {formatPrice(data.market.minimum)} to {formatPrice(data.market.maximum)}. Difference {formatPrice(data.market.difference)} ({data.market.differencePercent}%).
                    </p>
                    <MarketBar price={data.price ?? data.market.median} market={data.market} />
                  </>
                ) : (
                  <p className="mt-2 text-sm text-[#6f675e]">Not enough comparable listings to calculate a median.</p>
                )}
              </section>

              <section className="mt-8 border-t border-[#d9d3c8] pt-4">
                <h2 className="text-sm font-medium">Price history</h2>
                <p className="mt-1 text-xs text-[#6f675e]">Prices Forecourt has recorded for the lowest current listing. Earlier dealer prices are unknown.</p>
                <History listing={data.primary} />
              </section>
            </div>

            <div>
              <section>
                <h2 className="text-sm font-medium">
                  {data.listings.length > 1 ? "Same vehicle on other sites" : "Listing"}
                </h2>
                <ul className="mt-3 divide-y divide-[#e4dfd6] border-y border-[#e4dfd6]">
                  {data.listings.map((listing) => (
                    <li key={listing.id} className="py-3 text-sm">
                      <div className="flex items-baseline justify-between gap-3">
                        <span>{listing.source}</span>
                        <span className="font-medium">{formatPrice(listing.price)}</span>
                      </div>
                      <p className="mt-1 text-[#5c564e]">
                        {[listing.dealer, listing.location].filter(Boolean).join(" · ")}
                      </p>
                      {listing.sourceUrl ? (
                        <a href={listing.sourceUrl} className="mt-1 inline-block text-[#8a4b2f]">
                          View listing
                        </a>
                      ) : null}
                    </li>
                  ))}
                </ul>
              </section>

              <section className="mt-8">
                <h2 className="text-sm font-medium">Specifications</h2>
                <dl className="mt-3 grid grid-cols-2 gap-y-2 text-sm">
                  <Spec label="Year" value={data.year} />
                  <Spec label="Mileage" value={formatKm(data.mileage)} />
                  <Spec label="Transmission" value={data.transmission} />
                  <Spec label="Fuel" value={data.fuelType} />
                  <Spec label="Body" value={data.bodyType} />
                  <Spec label="Drive" value={data.driveType} />
                  <Spec label="Colour" value={data.colour} />
                  <Spec label="Condition" value={data.condition} />
                </dl>
              </section>
            </div>

            {data.comparables.length > 0 ? (
              <section className="lg:col-span-2">
                <h2 className="text-sm font-medium">Comparable cars</h2>
                <div className="mt-2">
                  {data.comparables.map((item) => (
                    <VehicleCard key={item.id} vehicle={item} />
                  ))}
                </div>
              </section>
            ) : null}
          </div>
        ) : null}
      </main>
    </div>
  )
}

function Spec({ label, value }: { label: string; value: string | number | null | undefined }) {
  return (
    <>
      <dt className="text-[#6f675e]">{label}</dt>
      <dd>{value ?? "Not listed"}</dd>
    </>
  )
}

function MarketBar({
  price,
  market,
}: {
  price: number
  market: { minimum: number; maximum: number }
}) {
  const span = market.maximum - market.minimum || 1
  const position = Math.min(100, Math.max(0, ((price - market.minimum) / span) * 100))
  return (
    <div className="mt-4">
      <div className="relative h-px bg-[#1c1917]">
        <span className="absolute -top-1 size-2 rounded-full bg-[#9a3412]" style={{ left: `${position}%` }} />
      </div>
      <div className="mt-2 flex justify-between text-xs text-[#6f675e]">
        <span>{formatPrice(market.minimum)}</span>
        <span>{formatPrice(market.maximum)}</span>
      </div>
    </div>
  )
}

function History({ listing }: { listing: VehicleDetail["primary"] }) {
  const points = listing.priceHistory
  const first = points[0]?.price ?? listing.price
  const current = listing.price
  const change = first != null && current != null ? current - first : null
  return (
    <div className="mt-3">
      {first != null && current != null ? (
        <p className="text-sm text-[#5c564e]">
          Originally seen at {formatPrice(first)}. Current {formatPrice(current)}.
          {change != null && change !== 0 ? ` Change ${formatPrice(change)}.` : " No change recorded."} {Math.max(points.length - 1, 0)} price change{points.length - 1 === 1 ? "" : "s"}.
        </p>
      ) : null}
      <ol className="mt-3 space-y-2">
        {points.map((point) => (
          <li key={point.recordedAt} className="flex items-center gap-3 text-sm">
            <span className="w-28">{formatPrice(point.price)}</span>
            <span className="h-px flex-1 bg-[#d9d3c8]" />
            <span className="size-2 rounded-full bg-[#1c1917]" />
            <span className="w-28 text-right text-xs text-[#6f675e]">
              {new Date(point.recordedAt).toLocaleDateString("en-ZA", { day: "numeric", month: "short" })}
            </span>
          </li>
        ))}
      </ol>
    </div>
  )
}
