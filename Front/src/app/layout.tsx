import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "Makers Loans",
  description: "Sistema de préstamos",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="es">
      <body>{children}</body>
    </html>
  );
}
