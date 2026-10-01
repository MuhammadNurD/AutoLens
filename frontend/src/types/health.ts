export type DatabaseHealth = {
  status: string
  vehicleCount: number | null
  detail: string | null
}

export type HealthResponse = {
  status: string
  service: string
  database: DatabaseHealth
}
