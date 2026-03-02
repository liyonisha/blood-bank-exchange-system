"use client";

import { useQuery } from "@tanstack/react-query";
import { Droplets, Award, Calendar, Bell, User, Activity, Clock, ArrowRight, MapPin } from "lucide-react";
import Link from "next/link";
import api from "@/lib/axios";
import { PageSpinner } from "@/components/ui/Spinner";
import { DonorDto } from "@/types";
import { useAuth } from "@/context/AuthContext";

interface AppointmentDto {
  id: string;
  hospitalName: string;
  scheduledAt: string;
  status: string;
}

const BLOOD_TYPE_LABELS: Record<string, string> = {
  APositive: "A+", ANegative: "A−", BPositive: "B+", BNegative: "B−",
  ABPositive: "AB+", ABNegative: "AB−", OPositive: "O+", ONegative: "O−",
};

function formatDate(d?: string | null) {
  if (!d) return "—";
  return new Date(d).toLocaleDateString("en-US", { year: "numeric", month: "short", day: "numeric" });
}

function formatDateTime(d?: string | null) {
  if (!d) return "—";
  const local = d.endsWith("Z") ? d.slice(0, -1) : d;
  return new Date(local).toLocaleString("en-US", {
    weekday: "short", month: "short", day: "numeric",
    hour: "2-digit", minute: "2-digit",
  });
}

function StatCard({ title, value, icon: Icon, color }: { title: string; value: string | number; icon: React.ElementType; color: string }) {
  return (
    <div className="bg-white rounded-xl p-5 shadow-sm border border-gray-100 flex items-center gap-4">
      <div className={`p-3 rounded-xl ${color}`}>
        <Icon className="h-5 w-5" />
      </div>
      <div>
        <p className="text-xs text-gray-500 font-medium">{title}</p>
        <p className="text-xl font-bold text-gray-900 mt-0.5">{value ?? "—"}</p>
      </div>
    </div>
  );
}

export default function DonorDashboard() {
  const { user } = useAuth();

  const { data: profile, isLoading, error } = useQuery<DonorDto>({
    queryKey: ["donor", "profile"],
    queryFn: async () => {
      const res = await api.get<DonorDto>("/donors/profile");
      return res.data;
    },
    retry: 1,
  });

  const { data: alerts } = useQuery<{ id: string; response: string; sentAt: string; hospitalName: string; bloodType: string }[]>({
    queryKey: ["donor", "alerts"],
    queryFn: async () => {
      const res = await api.get("/donors/alerts");
      return res.data?.items ?? res.data ?? [];
    },
    retry: 1,
  });

  const { data: appointments } = useQuery<AppointmentDto[]>({
    queryKey: ["donor", "appointments"],
    queryFn: async () => {
      const res = await api.get("/donors/appointments");
      return res.data?.items ?? res.data ?? [];
    },
    retry: 1,
  });

  if (isLoading) return <PageSpinner />;

  // Not yet a donor profile (just registered, no donor record yet)
  if (error || !profile) {
    return (
      <div className="space-y-6">
        <div className="rounded-2xl bg-gradient-to-r from-blood-700 to-blood-500 p-6 text-white">
          <h2 className="text-xl font-bold">Welcome, {user?.email}!</h2>
          <p className="text-blood-100 text-sm mt-1">
            Your account is set up. Complete your donor profile to get started.
          </p>
        </div>
        <div className="bg-white rounded-xl p-8 shadow-sm border border-gray-100 text-center">
          <User className="h-12 w-12 text-gray-300 mx-auto mb-3" />
          <h3 className="font-semibold text-gray-700 mb-1">Profile Not Found</h3>
          <p className="text-sm text-gray-500">
            Your donor profile could not be loaded. Please go to{" "}
            <a href="/donor/profile" className="text-blood-600 font-medium hover:underline">My Profile</a>{" "}
            to set up your donor information.
          </p>
        </div>
      </div>
    );
  }

  const bloodLabel = BLOOD_TYPE_LABELS[profile.bloodType as string] ?? profile.bloodType;
  const badge = profile.badge ?? "None";
  const totalDonations = profile.totalDonations ?? 0;
  const lastDonation = profile.lastDonationDate;
  const nextEligible = profile.nextEligibleDate;
  const availabilityStatus = profile.availabilityStatus ?? "Unknown";
  const phone = profile.phone ?? "—";
  const pendingAlerts = (alerts ?? []).filter((a) => a.response === "Pending").length;
  const upcomingAppointments = (appointments ?? [])
    .filter(a => a.status === "Booked")
    .slice(0, 3);

  return (
    <div className="space-y-6">
      {/* Welcome banner */}
      <div className="rounded-2xl bg-gradient-to-r from-blood-700 to-blood-500 p-6 text-white">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
          <div>
            <h2 className="text-xl font-bold">
              Welcome back, {profile.fullName}! 🩸
            </h2>
            <p className="text-blood-100 text-sm mt-1">
              Thank you for being a life saver.{" "}
              {nextEligible
                ? `Your next donation is eligible on ${formatDate(nextEligible)}.`
                : "You are eligible to donate now!"}
            </p>
          </div>
          <div className="text-center sm:text-right">
            <div className="text-5xl font-black">{bloodLabel}</div>
            <div className="text-blood-100 text-xs mt-0.5">Blood Type</div>
          </div>
        </div>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <StatCard title="Total Donations"  value={totalDonations}          icon={Droplets} color="bg-blood-100 text-blood-600" />
        <StatCard title="Donor Badge"      value={badge}                   icon={Award}    color="bg-yellow-100 text-yellow-600" />
        <StatCard title="Last Donation"    value={formatDate(lastDonation)} icon={Calendar} color="bg-green-100 text-green-600" />
        <StatCard title="Pending Alerts"   value={pendingAlerts}           icon={Bell}     color="bg-blue-100 text-blue-600" />
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Profile Summary */}
        <div className="bg-white rounded-xl p-5 shadow-sm border border-gray-100">
          <h3 className="font-semibold text-gray-900 mb-4 flex items-center gap-2">
            <User className="h-4 w-4 text-blood-600" /> Profile Summary
          </h3>
          <dl className="space-y-3">
            {[
              { label: "Full Name",     value: profile.fullName },
              { label: "Blood Type",    value: bloodLabel },
              { label: "Phone",         value: phone },
              { label: "Status",        value: availabilityStatus },
              { label: "Next Eligible", value: formatDate(nextEligible) },
              { label: "Last Donation", value: formatDate(lastDonation) },
            ].map(({ label, value }) => (
              <div key={label} className="flex justify-between items-center text-sm border-b border-gray-50 pb-2 last:border-0">
                <dt className="text-gray-500">{label}</dt>
                <dd className="font-medium text-gray-900">{value}</dd>
              </div>
            ))}
          </dl>
        </div>

        {/* Recent Alerts */}
        <div className="bg-white rounded-xl p-5 shadow-sm border border-gray-100">
          <h3 className="font-semibold text-gray-900 mb-4 flex items-center gap-2">
            <Bell className="h-4 w-4 text-blood-600" /> Recent Alerts
          </h3>
          <div className="space-y-3">
            {(alerts ?? []).slice(0, 4).map((a) => (
              <div key={a.id} className={`flex items-start gap-3 rounded-xl p-3 ${a.response === "Pending" ? "bg-blood-50 border border-blood-100" : "bg-gray-50"}`}>
                <div className={`mt-1.5 h-2 w-2 rounded-full shrink-0 ${a.response === "Pending" ? "bg-blood-500" : "bg-gray-300"}`} />
                <div className="min-w-0 flex-1">
                  <p className="text-sm font-medium text-gray-800">{a.hospitalName}</p>
                  <p className="text-xs text-gray-500">{a.bloodType} · {a.response}</p>
                </div>
              </div>
            ))}
            {(alerts ?? []).length === 0 && (
              <div className="text-center py-8">
                <Bell className="h-8 w-8 text-gray-200 mx-auto mb-2" />
                <p className="text-sm text-gray-400">No alerts yet</p>
              </div>
            )}
          </div>
          {(alerts ?? []).length > 0 && (
            <Link href="/donor/alerts" className="mt-3 flex items-center gap-1 text-xs text-blood-600 font-medium hover:underline">
              View all alerts <ArrowRight className="h-3 w-3" />
            </Link>
          )}
        </div>
      </div>

      {/* Upcoming Appointments */}
      <div className="bg-white rounded-xl shadow-sm border border-gray-100 overflow-hidden">
        <div className="flex items-center justify-between px-5 py-4 border-b border-gray-100">
          <h3 className="font-semibold text-gray-900 flex items-center gap-2">
            <Calendar className="h-4 w-4 text-blood-600" /> Upcoming Appointments
            {upcomingAppointments.length > 0 && (
              <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-700">
                {upcomingAppointments.length}
              </span>
            )}
          </h3>
          <Link href="/donor/appointments" className="flex items-center gap-1 text-xs text-blood-600 font-medium hover:underline">
            View all <ArrowRight className="h-3 w-3" />
          </Link>
        </div>

        {upcomingAppointments.length === 0 ? (
          <div className="py-12 text-center">
            <Calendar className="h-9 w-9 text-gray-200 mx-auto mb-2" />
            <p className="text-sm text-gray-400">No upcoming appointments</p>
            <Link href="/donor/appointments" className="mt-2 inline-block text-sm text-blood-600 font-medium hover:underline">
              Book one now
            </Link>
          </div>
        ) : (
          <div className="divide-y divide-gray-50">
            {upcomingAppointments.map((appt) => (
              <div key={appt.id} className="flex items-center gap-4 px-5 py-4 hover:bg-gray-50 transition-colors">
                {/* Date bubble */}
                <div className="shrink-0 flex flex-col items-center justify-center h-12 w-12 rounded-xl bg-blood-50 border border-blood-100">
                  <span className="text-xs font-semibold text-blood-700 leading-none">
                    {new Date(appt.scheduledAt.endsWith("Z") ? appt.scheduledAt.slice(0, -1) : appt.scheduledAt)
                      .toLocaleString("en-US", { month: "short" })}
                  </span>
                  <span className="text-xl font-black text-blood-600 leading-none">
                    {new Date(appt.scheduledAt.endsWith("Z") ? appt.scheduledAt.slice(0, -1) : appt.scheduledAt)
                      .getDate()}
                  </span>
                </div>

                {/* Info */}
                <div className="flex-1 min-w-0">
                  <p className="font-semibold text-gray-900 text-sm truncate">{appt.hospitalName}</p>
                  <p className="text-xs text-gray-500 mt-0.5 flex items-center gap-1">
                    <Clock className="h-3 w-3 shrink-0" />
                    {formatDateTime(appt.scheduledAt)}
                  </p>
                </div>

                {/* Status badge */}
                <span className="shrink-0 inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-700">
                  <Clock className="h-3 w-3" /> Booked
                </span>
              </div>
            ))}
          </div>
        )}
      </div>

      {/* Donation Progress */}
      <div className="bg-white rounded-xl p-5 shadow-sm border border-gray-100">
        <h3 className="font-semibold text-gray-900 mb-4 flex items-center gap-2">
          <Activity className="h-4 w-4 text-blood-600" /> Donation Progress
        </h3>
        <div className="flex items-center gap-4">
          <div className="flex-1">
            <div className="flex justify-between text-xs text-gray-500 mb-1">
              <span>{totalDonations} donations</span>
              <span>Next badge at {totalDonations < 1 ? 1 : totalDonations < 5 ? 5 : totalDonations < 10 ? 10 : 25} donations</span>
            </div>
            <div className="h-3 bg-gray-100 rounded-full overflow-hidden">
              <div
                className="h-full bg-gradient-to-r from-blood-500 to-blood-700 rounded-full transition-all"
                style={{ width: `${Math.min((totalDonations / 25) * 100, 100)}%` }}
              />
            </div>
          </div>
          <div className="text-center">
            <div className="text-lg font-bold text-blood-600">{badge}</div>
            <div className="text-xs text-gray-400">Current Badge</div>
          </div>
        </div>
      </div>
    </div>
  );
}
