"use client";

import { useState, useEffect } from "react";
import Sidebar from "./Sidebar";
import Topbar from "./Topbar";
import type { LucideIcon } from "lucide-react";

interface NavItem {
  href: string;
  label: string;
  icon: LucideIcon;
}

interface Props {
  navItems: NavItem[];
  title: string;
  children: React.ReactNode;
}

export default function DashboardShell({ navItems, title, children }: Props) {
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [mounted, setMounted] = useState(false);

  useEffect(() => {
    setMounted(true);
  }, []);

  return (
    <div className="flex h-screen overflow-hidden bg-gray-50" suppressHydrationWarning>
      {/* Mobile overlay — only after mount to avoid SSR mismatch */}
      {mounted && sidebarOpen && (
        <div
          suppressHydrationWarning
          className="fixed inset-0 z-40 bg-black/50 lg:hidden"
          onClick={() => setSidebarOpen(false)}
        />
      )}

      {/* Sidebar */}
      <div
        suppressHydrationWarning
        className={
          !mounted
            ? "hidden lg:block"
            : [
                "fixed inset-y-0 left-0 z-50 transition-transform duration-300",
                "lg:static lg:z-auto lg:translate-x-0",
                sidebarOpen ? "translate-x-0" : "-translate-x-full",
              ].join(" ")
        }
      >
        <Sidebar items={navItems} onClose={() => setSidebarOpen(false)} />
      </div>

      {/* Main */}
      <div className="flex flex-1 flex-col overflow-hidden min-w-0" suppressHydrationWarning>
        <Topbar navItems={navItems} onMenuClick={() => setSidebarOpen(true)} />
        <main className="flex-1 overflow-y-auto px-4 py-6 sm:px-6">
          {children}
        </main>
      </div>
    </div>
  );
}
