"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/context/AuthContext";

export default function Home() {
  const { user } = useAuth();
  const router = useRouter();

  useEffect(() => {
    if (!user) { router.replace("/login"); return; }
    switch (user.role) {
      case "SuperAdmin":    router.replace("/admin"); break;
      case "HospitalAdmin": router.replace("/hospital"); break;
      case "Doctor":        router.replace("/hospital"); break;
      case "Donor":         router.replace("/donor"); break;
      default:              router.replace("/login");
    }
  }, [user, router]);

  // Always show spinner — this page only exists to redirect
  return (
    <div className="flex h-screen items-center justify-center bg-gray-50">
      <div className="flex flex-col items-center gap-3">
        <div className="h-10 w-10 animate-spin rounded-full border-4 border-blood-600 border-t-transparent" />
        <p className="text-sm text-gray-400">Loading…</p>
      </div>
    </div>
  );
}
