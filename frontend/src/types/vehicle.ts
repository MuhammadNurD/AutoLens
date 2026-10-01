export type Market = {
  sampleSize: number
  median: number
  average: number
  minimum: number
  maximum: number
  difference: number
  differencePercent: number
  summary: string
}

export type VehicleCard = {
  id: string
  make: string
  model: string
  variant: string | null
  year: number | null
  mileage: number | null
  fuelType: string | null
  transmission: string | null
  bodyType: string | null
  colour: string | null
  price: number | null
  previousPrice: number | null
  location: string | null
  dealer: string | null
  source: string | null
  imageUrl: string | null
  sourceCount: number
  firstObserved: string | null
  priceReduction: number | null
  market: Market | null
}

export type PricePoint = {
  price: number
  recordedAt: string
}

export type Listing = {
  id: string
  source: string
  sourceUrl: string | null
  dealer: string | null
  location: string | null
  price: number | null
  previousPrice: number | null
  mileage: number | null
  firstObserved: string | null
  description: string | null
  imageUrl: string | null
  priceHistory: PricePoint[]
}

export type VehicleDetail = {
  id: string
  make: string
  model: string
  variant: string | null
  year: number | null
  mileage: number | null
  fuelType: string | null
  transmission: string | null
  bodyType: string | null
  driveType: string | null
  colour: string | null
  condition: string | null
  price: number | null
  imageUrl: string | null
  firstObserved: string | null
  market: Market | null
  primary: Listing
  listings: Listing[]
  comparables: VehicleCard[]
}

export type SearchResult = {
  total: number
  page: number
  pageSize: number
  items: VehicleCard[]
}

export type Facets = {
  makes: string[]
  models: string[]
  fuels: string[]
  transmissions: string[]
  bodyTypes: string[]
  locations: string[]
  sources: string[]
}
