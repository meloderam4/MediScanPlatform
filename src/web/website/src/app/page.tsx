import Link from "next/link";

export default function Home() {
  return (
    <>
      {/* Hero Section */}
      <section className="relative overflow-hidden bg-gradient-to-bl from-[#0F6B73] to-[#0A3D42] text-white">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-24 lg:py-32">
          <div className="max-w-2xl">
            <h1 className="text-4xl lg:text-6xl font-bold leading-tight mb-6">
              تحلیل هوشمند تصاویر پزشکی
            </h1>
            <p className="text-lg text-white/80 mb-8 leading-relaxed">
              پلتفرم MediScan با موتور پردازش آفلاین تصویر و هوش مصنوعی،
              نتایج آزمایش‌های پزشکی را به صورت دقیق و فوری تحلیل می‌کند.
            </p>
            <div className="flex flex-wrap gap-4">
              <Link
                href="/download"
                className="px-6 py-3 bg-white text-[#0F6B73] rounded-xl font-semibold hover:bg-gray-100 transition-colors"
              >
                دانلود اپلیکیشن
              </Link>
              <Link
                href="/products"
                className="px-6 py-3 border border-white/30 rounded-xl font-semibold hover:bg-white/10 transition-colors"
              >
                مشاهده محصولات
              </Link>
            </div>
          </div>
        </div>
      </section>

      {/* Features */}
      <section className="py-20">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <h2 className="text-3xl font-bold text-center mb-12 text-[#0A3D42]">
            قابلیت‌های پلتفرم
          </h2>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
            {[
              { title: "پردازش آفلاین", desc: "تحلیل تصویر بدون نیاز به اینترنت با OpenCV و TensorFlow Lite" },
              { title: "هوش مصنوعی", desc: "تشخیص بیماری، امتیاز ریسک و توصیه‌های پزشکی" },
              { title: "مدیریت پرونده", desc: "پوشه‌بندی، اشتراک‌گذاری و گزارش PDF با نمودار روند" },
              { title: "ارتباط پزشک-بیمار", desc: "چت، تماس صوتی و تصویri WebRTC" },
              { title: "ثبت QR", desc: "ثبت خودکار با اسکن QR محصول فیزیکی" },
              { title: "امنیت Enterprise", desc: "JWT، RBAC، رمزنگاری و Audit Log" },
            ].map((feature) => (
              <div
                key={feature.title}
                className="p-6 bg-white rounded-2xl shadow-sm border border-gray-100 hover:shadow-md transition-shadow"
              >
                <h3 className="text-lg font-semibold text-[#0F6B73] mb-2">{feature.title}</h3>
                <p className="text-gray-600 text-sm leading-relaxed">{feature.desc}</p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* Products Preview */}
      <section className="py-20 bg-white">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <h2 className="text-3xl font-bold text-center mb-12 text-[#0A3D42]">محصولات</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
            {[
              { name: "تست نوار ادرار", slug: "urine-test-strip", params: "۱۰ پارامتر" },
              { name: "تست عملکرد کلیه", slug: "kidney-function-test", params: "تحلیل تخصصی" },
            ].map((product) => (
              <Link
                key={product.slug}
                href={`/products/${product.slug}`}
                className="group p-8 rounded-2xl border border-gray-100 hover:border-[#0F6B73]/30 hover:shadow-lg transition-all"
              >
                <div className="w-16 h-16 rounded-xl bg-[#0F6B73]/10 flex items-center justify-center mb-4 group-hover:bg-[#0F6B73]/20 transition-colors">
                  <span className="text-2xl">🔬</span>
                </div>
                <h3 className="text-xl font-semibold mb-2">{product.name}</h3>
                <p className="text-gray-500 text-sm">{product.params}</p>
              </Link>
            ))}
          </div>
        </div>
      </section>

      {/* CTA */}
      <section className="py-20 bg-[#0F6B73] text-white text-center">
        <div className="max-w-3xl mx-auto px-4">
          <h2 className="text-3xl font-bold mb-4">آماده شروع هستید؟</h2>
          <p className="text-white/80 mb-8">اپلیکیشن MediScan را دانلود کنید و اولین تحلیل خود را انجام دهید.</p>
          <Link
            href="/download"
            className="inline-block px-8 py-3 bg-white text-[#0F6B73] rounded-xl font-semibold hover:bg-gray-100 transition-colors"
          >
            دانلود APK
          </Link>
        </div>
      </section>
    </>
  );
}
