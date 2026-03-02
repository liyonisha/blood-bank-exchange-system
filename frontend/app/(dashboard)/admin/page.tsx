"use client";

import {
  Hospital, Users, Droplets, ClipboardList,
  AlertTriangle, TrendingUp,
} from "lucide-react";
import StatCard from "@/components/ui/StatCard";
import RequestTrendChart from "@/components/charts/RequestTrendChart";
import BloodAvailabilityChart from "@/components/charts/BloodAvailabilityChart";
import DonorRegistrationChart from "@/components/charts/DonorRegistrationChart";
import { PageSpinner } from "@/components/ui/Spinner";
import { useAdminStats } from "@/hooks/useAdminStats";

export default function AdminDashboard() {
  const { data, isLoading, error } = useAdminStats();

  if (isLoading) return <PageSpinner />;
  if (error || !data) {
    return (
      <div className="flex h-64 items-center justify-center text-gray-400">
        Failed to load dashboard data
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* KPI cards */}
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-6">
        <StatCard
          title="Total Hospitals"
          value={data.totalHospitals}
          subtitle={`${data.activeHospitals} active`}
          icon={Hospital}
          iconClass="bg-blue-100 text-blue-600"
        />
        <StatCard
          title="Total Donors"
          value={data.totalDonors.toLocaleString()}
          subtitle={`${data.activeDonors} available`}
          icon={Users}
          iconClass="bg-green-100 text-green-600"
        />
        <StatCard
          title="Pending Requests"
          value={data.pendingRequests}
          icon={ClipboardList}
          iconClass="bg-yellow-100 text-yellow-600"
        />
        <StatCard
          title="Critical Inventories"
          value={data.criticalInventories}
          icon={AlertTriangle}
          iconClass="bg-red-100 text-red-600"
        />
        <StatCard
          title="Transfers This Month"
          value={data.totalTransfersThisMonth}
          icon={TrendingUp}
          iconClass="bg-purple-100 text-purple-600"
        />
        <StatCard
          title="Blood Types Tracked"
          value={data.bloodAvailability.length}
          icon={Droplets}
          iconClass="bg-blood-100 text-blood-600"
        />
      </div>

      {/* Charts row 1 */}
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        <RequestTrendChart data={data.requestTrend} title="Blood Requests (Last 30 Days)" />
        <DonorRegistrationChart data={data.donorRegistrationTrend} title="New Donors (Last 30 Days)" />
      </div>

      {/* Chart row 2 */}
      <BloodAvailabilityChart
        data={data.bloodAvailability}
        title="Blood Availability Across All Hospitals"
      />
    </div>
  );
}
