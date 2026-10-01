import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { BrowserRouter, Route, Routes } from "react-router"
import { Compare } from "@/pages/Compare"
import { Detail } from "@/pages/Detail"
import { Home } from "@/pages/Home"
import { Results } from "@/pages/Results"
import { Saved } from "@/pages/Saved"

const queryClient = new QueryClient()

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/vehicles" element={<Results />} />
          <Route path="/vehicles/:id" element={<Detail />} />
          <Route path="/compare" element={<Compare />} />
          <Route path="/saved" element={<Saved />} />
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  )
}
