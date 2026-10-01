import { Link } from "react-router"

export function Header() {
  return (
    <header className="border-b border-[#d9d3c8] bg-[#f3f0ea]">
      <div className="mx-auto flex h-14 max-w-6xl items-center justify-between px-4">
        <Link to="/" className="text-[15px] font-semibold tracking-tight">
          Forecourt
        </Link>
        <nav className="flex items-center gap-5 text-sm text-[#5c564e]">
          <Link to="/vehicles" className="hover:text-[#1c1917]">
            Cars
          </Link>
          <Link to="/saved" className="hover:text-[#1c1917]">
            Saved
          </Link>
        </nav>
      </div>
    </header>
  )
}
