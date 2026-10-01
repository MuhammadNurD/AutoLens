import { Link } from "react-router"
import { motion } from "motion/react"
import { formatKm, formatPrice, title } from "@/lib/format"
import type { VehicleCard as Vehicle } from "@/types/vehicle"

export function VehicleCard({ vehicle, index = 0 }: { vehicle: Vehicle; index?: number }) {
  const specs = [formatKm(vehicle.mileage), vehicle.transmission, vehicle.fuelType]
    .filter(Boolean)
    .join(" · ")

  return (
    <motion.article
      initial={{ opacity: 0, y: 6 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.25, delay: Math.min(index, 6) * 0.03 }}
      className="border-b border-[#e4dfd6]"
    >
      <Link
        to={`/vehicles/${vehicle.id}`}
        className="grid gap-3 py-4 sm:grid-cols-[180px_1fr] sm:gap-5"
      >
        <div className="aspect-[16/10] overflow-hidden bg-[#e7e1d6] sm:aspect-[4/3]">
          {vehicle.imageUrl ? (
            <img
              src={vehicle.imageUrl}
              alt=""
              className="h-full w-full object-cover transition duration-300 hover:scale-[1.03]"
            />
          ) : null}
        </div>
        <div className="min-w-0">
          <h2 className="text-[15px] font-medium tracking-tight">{title(vehicle)}</h2>
          <p className="mt-1 text-lg font-medium">{formatPrice(vehicle.price)}</p>
          {vehicle.market ? (
            <p className="mt-1 text-sm text-[#8a4b2f]">{vehicle.market.summary}</p>
          ) : null}
          <p className="mt-2 text-sm text-[#5c564e]">{specs}</p>
          <p className="text-sm text-[#5c564e]">{vehicle.location}</p>
          <p className="mt-3 flex flex-wrap gap-x-3 text-xs text-[#6f675e]">
            <span>{vehicle.dealer}</span>
            <span>{vehicle.source}</span>
            {vehicle.sourceCount > 1 ? (
              <span>Also listed on {vehicle.sourceCount - 1} other site{vehicle.sourceCount > 2 ? "s" : ""}</span>
            ) : null}
          </p>
        </div>
      </Link>
    </motion.article>
  )
}
