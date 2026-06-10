import type { Metadata } from "next";
import "./globals.css";
import { AuthProvider } from "@/contexts/AuthContext";

export const metadata: Metadata = {
  title: "Phương Nam CRM | Hệ thống Quản lý Bất động sản",
  description: "Hệ thống CRM & Quản lý Dự án - Công ty TNHH BĐS và Xây dựng Phương Nam",
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="vi">
      <body suppressHydrationWarning>
        <AuthProvider>
          {children}
        </AuthProvider>
      </body>
    </html>
  );
}
