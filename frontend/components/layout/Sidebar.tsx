"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { cn } from "@/lib/utils";
import { useAuth } from "@/context/AuthContext";
import { Droplets, X } from "lucide-react";
import type { LucideIcon } from "lucide-react";

interface NavItem {
  href: string;
  label: string;
  icon: LucideIcon;
}

interface Props {
  items: NavItem[];
  onClose?: () => void;
}

export default function Sidebar({ items, onClose }: Props) {
  const pathname = usePathname();
  const { user } = useAuth();

  return (
    <aside className="flex h-full flex-col bg-gray-900 text-white w-64">
      {/* Header */}
      <div className="flex items-center justify-between px-5 py-4 border-b border-gray-800">
        <div className="flex items-center gap-2">
          <div className="p-1.5 rounded-lg bg-blood-600">
            <Droplets className="h-5 w-5 text-white" />
          </div>
          <span className="font-bold text-lg">BloodBank</span>
        </div>
        {onClose && (
          <button onClick={onClose} className="lg:hidden text-gray-400 hover:text-white">
            <X className="h-5 w-5" />
          </button>
        )}
      </div>

      {/* User info */}
      <div className="px-5 py-4 border-b border-gray-800">
        <p className="text-sm font-medium text-white truncate">{user?.fullName ?? user?.email}</p>
        <p className="text-xs text-gray-400 mt-0.5 truncate">{user?.email}</p>
        <span className="mt-2 inline-block rounded-full bg-blood-600/20 px-2 py-0.5 text-xs font-medium text-blood-300">
          {user?.role}
        </span>
      </div>

      {/* Nav */}
      <nav className="flex-1 overflow-y-auto px-3 py-4 space-y-1">
        {items.map(({ href, label, icon: Icon }) => {
          // Dashboard links (no sub-pages) must match exactly; all others allow prefix match
        const isDashboard = href === "/admin" || href === "/donor" || href === "/hospital";
        const active = isDashboard
          ? pathname === href
          : pathname === href || pathname.startsWith(href + "/");
          return (
            <Link
              key={href}
              href={href}
              onClick={onClose}
              className={cn(
                "flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition",
                active
                  ? "bg-blood-600 text-white"
                  : "text-gray-400 hover:bg-gray-800 hover:text-white"
              )}
            >
              <Icon className="h-4 w-4 shrink-0" />
              {label}
            </Link>
          );
        })}
      </nav>
    </aside>
  );
}
