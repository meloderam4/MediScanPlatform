import Link from "next/link";

export function Footer() {
  return (
    <footer className="bg-[#0A3D42] text-white">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-8">
          <div>
            <h3 className="text-lg font-bold mb-4">MediScan</h3>
            <p className="text-sm text-gray-300 leading-relaxed">
              پلتفرم پیشرفته تحلیل تصاویر پزشکی با هوش مصنوعی
            </p>
          </div>
          <div>
            <h4 className="font-semibold mb-3">محصولات</h4>
            <ul className="space-y-2 text-sm text-gray-300">
              <li><Link href="/products/urine-test-strip" className="hover:text-white">تست نوار ادرار</Link></li>
              <li><Link href="/products/kidney-function-test" className="hover:text-white">تست عملکرد کلیه</Link></li>
            </ul>
          </div>
          <div>
            <h4 className="font-semibold mb-3">لینک‌ها</h4>
            <ul className="space-y-2 text-sm text-gray-300">
              <li><Link href="/about" className="hover:text-white">درباره ما</Link></li>
              <li><Link href="/education" className="hover:text-white">آموزش</Link></li>
              <li><Link href="/investment" className="hover:text-white">سرمایه‌گذاری</Link></li>
            </ul>
          </div>
          <div>
            <h4 className="font-semibold mb-3">تماس</h4>
            <ul className="space-y-2 text-sm text-gray-300">
              <li>info@mediscan.health</li>
              <li>support@mediscan.health</li>
            </ul>
          </div>
        </div>
        <div className="border-t border-white/10 mt-8 pt-8 text-center text-sm text-gray-400">
          © {new Date().getFullYear()} MediScan. All rights reserved.
        </div>
      </div>
    </footer>
  );
}
