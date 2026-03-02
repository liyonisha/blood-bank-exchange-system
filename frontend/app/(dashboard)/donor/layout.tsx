"use client";

import DashboardShell from "@/components/layout/DashboardShell";
import AuthGuard from "@/components/layout/AuthGuard";
import { LayoutDashboard, User, Bell, Calendar, Heart } from "lucide-react";

const navItems = [
  { href: "/donor",              label: "Dashboard",       icon: LayoutDashboard },
  { href: "/donor/profile",      label: "My Profile",      icon: User },
  { href: "/donor/alerts",       label: "Alerts",          icon: Bell },
  { href: "/donor/appointments", label: "Appointments",    icon: Calendar },
  { href: "/donor/health",       label: "Health Passport", icon: Heart },
];

export default function DonorLayout({ children }: { children: React.ReactNode }) {
  return (
    <AuthGuard allowedRoles={["Donor"]}>
      <DashboardShell navItems={navItems} title="Donor Portal">
        {children}
      </DashboardShell>
    </AuthGuard>
  );
}
