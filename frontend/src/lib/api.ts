export const apiBase = import.meta.env.VITE_API_URL ?? "http://127.0.0.1:5088"

export async function getJson<T>(path: string): Promise<T> {
  const response = await fetch(`${apiBase}${path}`)
  if (!response.ok) {
    throw new Error(`Request failed (${response.status})`)
  }
  return response.json() as Promise<T>
}
