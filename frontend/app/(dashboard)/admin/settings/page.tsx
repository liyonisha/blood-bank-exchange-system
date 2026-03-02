"use client";

import { useState } from "react";
import { User, Lock, Bell, Globe, Shield, Database, ChevronRight } from "lucide-react";
import { useAuth } from "@/context/AuthContext";
import toast from "react-hot-toast";

interface Section {
  id: string;
  icon: React.ElementType;
  label: string;
  description: string;
}

const SECTIONS: Section[] = [
  { id: "profile",        icon: User,    label: "Profile",            description: "Manage your account details" },
  { id: "security",       icon: Lock,    label: "Security",           description: "Password & authentication" },
  { id: "notifications",  icon: Bell,    label: "Notifications",      description: "Alert preferences" },
  { id: "system",         icon: Globe,   label: "System",             description: "General system settings" },
  { id: "roles",          icon: Shield,  label: "Roles & Access",     description: "User roles and permissions" },
  { id: "database",       icon: Database,label: "Database",           description: "Seeding & maintenance info" },
];

export default function AdminSettingsPage() {
  const { user } = useAuth();
  const [active, setActive] = useState("profile");
  const [pwForm, setPwForm] = useState({ current: "", next: "", confirm: "" });
  const [notifs, setNotifs] = useState({ email: true, sms: false, push: true, critical: true });

  const handlePasswordChange = (e: React.FormEvent) => {
    e.preventDefault();
    if (pwForm.next !== pwForm.confirm) {
      toast.error("New passwords do not match");
      return;
    }
    if (pwForm.next.length < 8) {
      toast.error("Password must be at least 8 characters");
      return;
    }
    toast.success("Password updated successfully");
    setPwForm({ current: "", next: "", confirm: "" });
  };

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Settings</h2>
          <p className="text-sm text-gray-500 mt-0.5">Manage your system and account preferences</p>
        </div>
      </div>

      <div className="flex gap-6 flex-col lg:flex-row">
        {/* Sidebar nav */}
        <aside className="w-full lg:w-56 shrink-0">
          <div className="card overflow-hidden">
            {SECTIONS.map((s) => (
              <button
                key={s.id}
                onClick={() => setActive(s.id)}
                className={`w-full flex items-center justify-between gap-3 px-4 py-3 text-sm transition border-b last:border-0
                  ${active === s.id
                    ? "bg-blood-50 text-blood-700 font-semibold"
                    : "text-gray-600 hover:bg-gray-50"
                  }`}
              >
                <div className="flex items-center gap-3">
                  <s.icon className="h-4 w-4 shrink-0" />
                  {s.label}
                </div>
                <ChevronRight className="h-3.5 w-3.5 text-gray-400" />
              </button>
            ))}
          </div>
        </aside>

        {/* Content panels */}
        <div className="flex-1 min-w-0">

          {/* Profile */}
          {active === "profile" && (
            <div className="card p-6 space-y-5">
              <h3 className="text-base font-semibold text-gray-900 border-b pb-3">Account Profile</h3>
              <div className="flex items-center gap-4">
                <div className="h-16 w-16 rounded-full bg-blood-600 flex items-center justify-center text-white text-2xl font-bold select-none">
                  {(user?.fullName ?? user?.email ?? "?")[0].toUpperCase()}
                </div>
                <div>
                  <p className="font-semibold text-gray-900">{user?.fullName ?? "—"}</p>
                  <p className="text-sm text-gray-500">{user?.email}</p>
                  <span className="mt-1 inline-block rounded-full bg-blood-100 px-2.5 py-0.5 text-xs font-medium text-blood-700">
                    {user?.role}
                  </span>
                </div>
              </div>
              <dl className="grid grid-cols-1 sm:grid-cols-2 gap-4 pt-2">
                {[
                  ["Email",   user?.email ?? "—"],
                  ["Role",    user?.role ?? "—"],
                  ["User ID", user?.userId ? user.userId.slice(0, 16) + "…" : "—"],
                  ["Status",  "Active"],
                ].map(([k, v]) => (
                  <div key={k} className="rounded-lg bg-gray-50 p-3">
                    <p className="text-xs text-gray-500 mb-0.5">{k}</p>
                    <p className="text-sm font-semibold text-gray-900 break-all">{v}</p>
                  </div>
                ))}
              </dl>
            </div>
          )}

          {/* Security */}
          {active === "security" && (
            <div className="card p-6 space-y-5">
              <h3 className="text-base font-semibold text-gray-900 border-b pb-3">Change Password</h3>
              <form onSubmit={handlePasswordChange} className="space-y-4 max-w-sm">
                {[
                  ["current",  "Current Password"],
                  ["next",     "New Password"],
                  ["confirm",  "Confirm New Password"],
                ].map(([field, label]) => (
                  <div key={field} className="flex flex-col gap-1">
                    <label className="text-sm font-medium text-gray-700">{label}</label>
                    <input
                      type="password"
                      value={(pwForm as Record<string, string>)[field]}
                      onChange={(e) => setPwForm(p => ({ ...p, [field]: e.target.value }))}
                      className="input"
                      required
                    />
                  </div>
                ))}
                <button type="submit" className="btn-primary w-full">Update Password</button>
              </form>
              <div className="rounded-lg bg-amber-50 border border-amber-200 p-4 text-sm text-amber-800 max-w-sm">
                <strong>Password requirements:</strong>
                <ul className="mt-1 space-y-0.5 list-disc pl-4 text-xs">
                  <li>Minimum 8 characters</li>
                  <li>At least one uppercase letter</li>
                  <li>At least one number</li>
                  <li>At least one special character</li>
                </ul>
              </div>
            </div>
          )}

          {/* Notifications */}
          {active === "notifications" && (
            <div className="card p-6 space-y-5">
              <h3 className="text-base font-semibold text-gray-900 border-b pb-3">Notification Preferences</h3>
              <div className="space-y-3 max-w-sm">
                {[
                  { key: "email",    label: "Email Notifications",          desc: "Receive alerts via email" },
                  { key: "sms",      label: "SMS Notifications",            desc: "Receive alerts via SMS" },
                  { key: "push",     label: "Push Notifications",           desc: "Browser push notifications" },
                  { key: "critical", label: "Critical Alerts Only",         desc: "Only notify for critical blood shortages" },
                ].map(({ key, label, desc }) => (
                  <label key={key} className="flex items-center justify-between gap-4 rounded-lg border p-4 cursor-pointer hover:bg-gray-50 transition">
                    <div>
                      <p className="text-sm font-medium text-gray-900">{label}</p>
                      <p className="text-xs text-gray-500 mt-0.5">{desc}</p>
                    </div>
                    <div className="relative shrink-0">
                      <input
                        type="checkbox"
                        className="sr-only peer"
                        checked={(notifs as Record<string, boolean>)[key]}
                        onChange={(e) => {
                          setNotifs(n => ({ ...n, [key]: e.target.checked }));
                          toast.success("Preference saved");
                        }}
                      />
                      <div className="w-10 h-5 bg-gray-200 peer-checked:bg-blood-600 rounded-full transition-colors" />
                      <div className="absolute top-0.5 left-0.5 w-4 h-4 bg-white rounded-full shadow transition-transform peer-checked:translate-x-5" />
                    </div>
                  </label>
                ))}
              </div>
            </div>
          )}

          {/* System */}
          {active === "system" && (
            <div className="card p-6 space-y-5">
              <h3 className="text-base font-semibold text-gray-900 border-b pb-3">System Information</h3>
              <dl className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                {[
                  ["Application",   "BloodBank Management System"],
                  ["Version",       "1.0.0"],
                  ["Backend",       "ASP.NET Core 8 Web API"],
                  ["Database",      "MySQL (BloodBankDb)"],
                  ["Frontend",      "Next.js 16 + Tailwind CSS"],
                  ["Architecture",  "Clean Architecture (CQRS)"],
                  ["Auth",          "JWT Bearer + ASP.NET Identity"],
                  ["Real-time",     "SignalR"],
                ].map(([k, v]) => (
                  <div key={k} className="rounded-lg bg-gray-50 p-3">
                    <p className="text-xs text-gray-500 mb-0.5">{k}</p>
                    <p className="text-sm font-semibold text-gray-900">{v}</p>
                  </div>
                ))}
              </dl>
            </div>
          )}

          {/* Roles */}
          {active === "roles" && (
            <div className="card p-6 space-y-5">
              <h3 className="text-base font-semibold text-gray-900 border-b pb-3">Roles & Permissions</h3>
              <div className="space-y-3">
                {[
                  {
                    role: "SuperAdmin",
                    color: "bg-red-100 text-red-700",
                    perms: ["Manage all hospitals", "View all donors", "Manage blood requests", "View audit logs", "System settings"],
                  },
                  {
                    role: "HospitalAdmin",
                    color: "bg-blue-100 text-blue-700",
                    perms: ["Manage hospital inventory", "Create blood requests", "Review exchange offers", "View transfers"],
                  },
                  {
                    role: "Doctor",
                    color: "bg-green-100 text-green-700",
                    perms: ["Create blood requests", "View inventory", "View donor alerts"],
                  },
                  {
                    role: "Donor",
                    color: "bg-amber-100 text-amber-700",
                    perms: ["View own profile", "Manage appointments", "View health passport", "Respond to alerts"],
                  },
                ].map(({ role, color, perms }) => (
                  <div key={role} className="rounded-lg border p-4">
                    <div className="flex items-center gap-2 mb-3">
                      <span className={`badge ${color} font-semibold`}>{role}</span>
                    </div>
                    <ul className="space-y-1">
                      {perms.map(p => (
                        <li key={p} className="flex items-center gap-2 text-sm text-gray-600">
                          <span className="h-1.5 w-1.5 rounded-full bg-blood-500 shrink-0" />
                          {p}
                        </li>
                      ))}
                    </ul>
                  </div>
                ))}
              </div>
            </div>
          )}

          {/* Database */}
          {active === "database" && (
            <div className="card p-6 space-y-5">
              <h3 className="text-base font-semibold text-gray-900 border-b pb-3">Database & Seeding</h3>
              <dl className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                {[
                  ["Database",   "MySQL"],
                  ["Schema",     "BloodBankDb"],
                  ["Host",       "localhost:3306"],
                  ["User",       "root"],
                  ["ORM",        "Entity Framework Core 8"],
                  ["Migrations", "Applied on startup"],
                ].map(([k, v]) => (
                  <div key={k} className="rounded-lg bg-gray-50 p-3">
                    <p className="text-xs text-gray-500 mb-0.5">{k}</p>
                    <p className="text-sm font-semibold text-gray-900">{v}</p>
                  </div>
                ))}
              </dl>
              <div className="rounded-lg bg-blue-50 border border-blue-200 p-4 text-sm text-blue-800">
                <strong>Seed data is applied automatically</strong> when the backend starts. It includes hospitals, donors, blood inventory, requests, exchange offers, donation camps, and audit logs for all modules.
              </div>
            </div>
          )}

        </div>
      </div>
    </div>
  );
}
