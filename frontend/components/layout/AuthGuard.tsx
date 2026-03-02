"use client";

import { useEffect, useRef } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/context/AuthContext";
import { UserRole } from "@/types";

interface Props {
  children: React.ReactNode;
  allowedRoles?: UserRole[];
}

function getRolePath(role: UserRole): string {
  switch (role) {
    case "SuperAdmin":    return "/admin";
    case "HospitalAdmin": return "/hospital";
    case "Doctor":        return "/hospital";
    case "Donor":         return "/donor";
    default:              return "/login";
  }
}

export default function AuthGuard({ children, allowedRoles }: Props) {
  const { user } = useAuth();
  const router   = useRouter();
  const redirected = useRef(false);

  useEffect(() => {
    if (redirected.current) return;

    if (!user) {
      redirected.current = true;
      router.replace("/login");
      return;
    }

    if (allowedRoles && !allowedRoles.includes(user.role)) {
      redirected.current = true;
      router.replace(getRolePath(user.role));
    }
  }, [user, router, allowedRoles]);

  // User confirmed — render children immediately
  if (user && (!allowedRoles || allowedRoles.includes(user.role))) {
    return <>{children}</>;
  }

  // No user — show nothing while redirect happens
  return null;
}
