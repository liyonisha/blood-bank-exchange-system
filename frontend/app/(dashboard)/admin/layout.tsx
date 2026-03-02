"use client";

import DashboardShell from "@/components/layout/DashboardShell";
import AuthGuard from "@/components/layout/AuthGuard";
import {
  LayoutDashboard, Hospital, Users, Droplets,
  ClipboardList, Settings, Shield,
} from "lucide-react";

const navItems = [
  { href: "/admin",            label: "Dashboard",   icon: LayoutDashboard },
  { href: "/admin/hospitals",  label: "Hospitals",   icon: Hospital },
  { href: "/admin/donors",     label: "Donors",      icon: Users },
  { href: "/admin/inventory",  label: "Inventory",   icon: Droplets },
  { href: "/admin/requests",   label: "Requests",    icon: ClipboardList },
  { href: "/admin/audit-log",  label: "Audit Log",   icon: Shield },
  { href: "/admin/settings",   label: "Settings",    icon: Settings },
];

export default function AdminLayout({ children }: { children: React.ReactNode }) {
  return (
    <AuthGuard allowedRoles={["SuperAdmin"]}>
      <DashboardShell navItems={navItems} title="Super Admin">
        {children}
      </DashboardShell>
    </AuthGuard>
  );
}
