import type { Metadata } from "next";
import { Inter } from "next/font/google";
import "./globals.css";
import { Navbar } from "@/components/Navbar";
import { Footer } from "@/components/Footer";

const inter = Inter({ subsets: ["latin"], variable: "--font-inter" });

export const metadata: Metadata = {
  title: "MediScan — Enterprise Healthcare Platform",
  description: "Advanced medical image analysis, AI-powered diagnostics, and patient care management.",
  keywords: ["healthcare", "medical analysis", "urine test", "AI diagnostics"],
  openGraph: {
    title: "MediScan Healthcare Platform",
    description: "Enterprise medical image analysis and patient care",
    type: "website",
  },
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="fa" dir="rtl" className={`${inter.variable} h-full`}>
      <body className="min-h-full flex flex-col bg-[#F8FAFB] text-gray-900 antialiased">
        <Navbar />
        <main className="flex-1">{children}</main>
        <Footer />
      </body>
    </html>
  );
}
