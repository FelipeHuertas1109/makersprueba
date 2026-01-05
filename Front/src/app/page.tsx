"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { getToken, getRole } from "@/lib/storage";

export default function HomePage() {
  const router = useRouter();

  useEffect(() => {
    const token = getToken();
    const role = getRole();

    if (token) {
      if (role === "Admin") {
        router.replace("/admin");
      } else {
        router.replace("/user");
      }
    } else {
      router.replace("/login");
    }
  }, [router]);

  return (
    <div className="loading">
      <p>Cargando...</p>
    </div>
  );
}
