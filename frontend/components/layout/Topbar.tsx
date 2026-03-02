"use client";

import { Menu, Bell, LogOut } from "lucide-react";
import { useAuth } from "@/context/AuthContext";
import { useRouter, usePathname } from "next/navigation";
import toast from "react-hot-toast";
import type { LucideIcon } from "lucide-react";

interface NavItem {
  href: string;
  label: string;
  icon: LucideIcon;
}

interface Props {
  navItems: NavItem[];
  onMenuClick: () => void;
}

export default function Topbar({ navItems, onMenuClick }: Props) {
  const { logout, user } = useAuth();
  const router   = useRouter();
  const pathname = usePathname();

  // Find the deepest matching nav item for current path
  // Root dashboard links must match exactly to avoid polluting sub-page titles
  const active = navItems
    .filter(n => {
      const isDashboard = n.href === "/admin" || n.href === "/donor" || n.href === "/hospital";
      return isDashboard
        ? pathname === n.href
        : pathname === n.href || pathname.startsWith(n.href + "/");
    })
    .sort((a, b) => b.href.length - a.href.length)[0];

  const title = active?.label ?? "Dashboard";

  const handleLogout = () => {
    logout();
    toast.success("Logged out");
    router.push("/login");
  };

  return (
    <header className="sticky top-0 z-30 flex h-16 items-center gap-4 border-b bg-white px-4 sm:px-6 shadow-sm">
      <button
        onClick={onMenuClick}
        className="lg:hidden rounded-lg p-2 text-gray-500 hover:bg-gray-100"
      >
        <Menu className="h-5 w-5" />
      </button>

      <h1 className="flex-1 text-lg font-semibold text-gray-900">{title}</h1>

      <div className="flex items-center gap-2">
        <button className="relative rounded-lg p-2 text-gray-500 hover:bg-gray-100">
          <Bell className="h-5 w-5" />
          <span className="absolute right-1.5 top-1.5 h-2 w-2 rounded-full bg-blood-600" />
        </button>

        <div className="h-6 w-px bg-gray-200" />

        <div className="flex items-center gap-2">
          <div className="h-8 w-8 rounded-full bg-blood-600 flex items-center justify-center text-white text-sm font-bold select-none">
            {(user?.fullName ?? user?.email ?? "?")[0].toUpperCase()}
          </div>
          <span className="hidden sm:block text-sm font-medium text-gray-700 max-w-[160px] truncate">
            {user?.fullName ?? user?.email}
          </span>
        </div>

        <button
          onClick={handleLogout}
          className="rounded-lg p-2 text-gray-500 hover:bg-red-50 hover:text-red-600 transition"
          title="Logout"
        >
          <LogOut className="h-5 w-5" />
        </button>
      </div>
    </header>
  );
}
