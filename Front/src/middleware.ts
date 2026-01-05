import { NextResponse } from "next/server";
import type { NextRequest } from "next/server";

export function middleware(req: NextRequest) {
  const { pathname } = req.nextUrl;

  const token = req.cookies.get("makers_token")?.value;
  const role = req.cookies.get("makers_role")?.value;

  const isLoginRoute = pathname === "/login" || pathname === "/";
  const isRegisterRoute = pathname === "/register";
  const isAdminRoute = pathname.startsWith("/admin");
  const isUserRoute = pathname.startsWith("/user");

  if ((isAdminRoute || isUserRoute) && !token) {
    return NextResponse.redirect(new URL("/login", req.url));
  }

  if ((isLoginRoute || isRegisterRoute) && token) {
    const target = role === "Admin" ? "/admin" : "/user";
    return NextResponse.redirect(new URL(target, req.url));
  }

  if (isAdminRoute && role !== "Admin") {
    return NextResponse.redirect(new URL("/user", req.url));
  }

  if (isUserRoute && role !== "User" && role !== "Admin") {
    return NextResponse.redirect(new URL("/login", req.url));
  }

  return NextResponse.next();
}

export const config = {
  matcher: ["/", "/login", "/register", "/admin/:path*", "/user/:path*"],
};
