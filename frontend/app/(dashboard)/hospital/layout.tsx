"use client";

import DashboardShell from "@/components/layout/DashboardShell";
import AuthGuard from "@/components/layout/AuthGuard";
import {
  LayoutDashboard, Droplets, ClipboardList,
  ArrowLeftRight, Syringe, Calendar,
} from "lucide-react";

const navItems = [
  { href: "/hospital",           label: "Dashboard",   icon: LayoutDashboard },
  { href: "/hospital/inventory", label: "Inventory",   icon: Droplets },
  { href: "/hospital/requests",  label: "Requests",    icon: ClipboardList },
  { href: "/hospital/offers",    label: "Offers",      icon: ArrowLeftRight },
  { href: "/hospital/transfers", label: "Transfers",   icon: Syringe },
  { href: "/hospital/camps",     label: "Camps",       icon: Calendar },
];

export default function HospitalLayout({ children }: { children: React.ReactNode }) {
  return (
    <AuthGuard allowedRoles={["HospitalAdmin", "Doctor"]}>
      <DashboardShell navItems={navItems} title="Hospital Admin">
        {children}
      </DashboardShell>
    </AuthGuard>
  );
}
