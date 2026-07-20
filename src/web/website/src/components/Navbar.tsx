import Link from "next/link";

const navLinks = [
  { href: "/", label: "خانه" },
  { href: "/about", label: "درباره ما" },
  { href: "/products", label: "محصولات" },
  { href: "/education", label: "آموزش" },
  { href: "/investment", label: "سرمایه‌گذاری" },
  { href: "/download", label: "دانلود" },
  { href: "/contact", label: "تماس" },
];

export function Navbar() {
  return (
    <header className="sticky top-0 z-50 bg-white/80 backdrop-blur-md border-b border-gray-100">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex items-center justify-between h-16">
          <Link href="/" className="flex items-center gap-2">
            <div className="w-9 h-9 rounded-xl bg-[#0F6B73] flex items-center justify-center">
              <span className="text-white font-bold text-lg">M</span>
            </div>
            <span className="text-xl font-bold text-[#0F6B73]">MediScan</span>
          </Link>

          <nav className="hidden md:flex items-center gap-6">
            {navLinks.map((link) => (
              <Link
                key={link.href}
                href={link.href}
                className="text-sm text-gray-600 hover:text-[#0F6B73] transition-colors"
              >
                {link.label}
              </Link>
            ))}
          </nav>

          <div className="flex items-center gap-3">
            <Link
              href="/login"
              className="text-sm text-[#0F6B73] hover:underline"
            >
              ورود کاربر
            </Link>
            <Link
              href="/doctor-login"
              className="px-4 py-2 text-sm bg-[#0F6B73] text-white rounded-xl hover:bg-[#0A3D42] transition-colors"
            >
              ورود پزشک
            </Link>
          </div>
        </div>
      </div>
    </header>
  );
}
