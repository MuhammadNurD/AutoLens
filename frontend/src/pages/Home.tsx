import { useState } from "react"
import { useNavigate } from "react-router"
import { Header } from "@/components/Header"
import { Button } from "@/components/ui/button"
import { paramsFromFilters, emptyFilters } from "@/lib/search"

export function Home() {
  const navigate = useNavigate()
  const [make, setMake] = useState("")
  const [model, setModel] = useState("")
  const [maxPrice, setMaxPrice] = useState("")
  const [location, setLocation] = useState("")

  function search(event: React.FormEvent) {
    event.preventDefault()
    const params = paramsFromFilters({
      ...emptyFilters,
      make,
      model,
      maxPrice,
      location,
    })
    navigate(`/vehicles?${params.toString()}`)
  }

  return (
    <div className="min-h-svh bg-[#f3f0ea] text-[#1c1917]">
      <Header />
      <main className="mx-auto max-w-6xl px-4 py-10 sm:py-14">
        <p className="text-xs tracking-[0.14em] text-[#8a4b2f] uppercase">Cars for sale</p>
        <h1 className="mt-3 max-w-xl text-[1.75rem] leading-tight font-medium tracking-tight sm:text-[2.125rem]">
          See the asking price next to the rest of the market.
        </h1>
        <p className="mt-3 max-w-lg text-[15px] leading-relaxed text-[#5c564e]">
          Forecourt groups the same car across listing sites, keeps the prices it has actually seen, and shows how an asking price compares with similar cars.
        </p>

        <form onSubmit={search} className="mt-8 grid gap-3 border-y border-[#d9d3c8] py-4 sm:grid-cols-[1fr_1fr_1fr_1fr_auto] sm:items-end">
          <label className="text-xs text-[#6f675e]">
            Make
            <input className="mt-1 w-full border border-[#cfc8bc] bg-white px-2 py-2 text-sm" value={make} onChange={(event) => setMake(event.target.value)} placeholder="BMW" />
          </label>
          <label className="text-xs text-[#6f675e]">
            Model
            <input className="mt-1 w-full border border-[#cfc8bc] bg-white px-2 py-2 text-sm" value={model} onChange={(event) => setModel(event.target.value)} placeholder="320i" />
          </label>
          <label className="text-xs text-[#6f675e]">
            Max price
            <input className="mt-1 w-full border border-[#cfc8bc] bg-white px-2 py-2 text-sm" inputMode="numeric" value={maxPrice} onChange={(event) => setMaxPrice(event.target.value)} placeholder="450000" />
          </label>
          <label className="text-xs text-[#6f675e]">
            Location
            <input className="mt-1 w-full border border-[#cfc8bc] bg-white px-2 py-2 text-sm" value={location} onChange={(event) => setLocation(event.target.value)} placeholder="Cape Town" />
          </label>
          <Button type="submit" className="h-10 rounded-sm px-4">
            Search
          </Button>
        </form>
      </main>
    </div>
  )
}
