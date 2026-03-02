"use client";

import { useQuery } from "@tanstack/react-query";
import { Droplets, ClipboardList, AlertTriangle, ArrowLeftRight, TrendingUp } from "lucide-react";
import api from "@/lib/axios";
import StatCard from "@/components/ui/StatCard";
import RequestTrendChart from "@/components/charts/RequestTrendChart";
import BloodAvailabilityChart from "@/components/charts/BloodAvailabilityChart";
import { PageSpinner } from "@/components/ui/Spinner";
import { HospitalDashboardStats } from "@/types";

export default function HospitalDashboard() {
  const { data, isLoading } = useQuery<HospitalDashboardStats>({
    queryKey: ["hospital", "stats"],
    queryFn: async () => {
      const res = await api.get<HospitalDashboardStats>("/hospitals/my/dashboard-stats");
      return res.data;
    },
  });

  if (isLoading) return <PageSpinner />;
  if (!data) return <div className="flex h-64 items-center justify-center text-gray-400">Failed to load</div>;

  return (
    <div className="space-y-6">
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-5">
        <StatCard title="Total Units" value={data.totalInventoryUnits} icon={Droplets} iconClass="bg-blood-100 text-blood-600" />
        <StatCard title="Critical Blood Types" value={data.criticalBloodTypes} icon={AlertTriangle} iconClass="bg-red-100 text-red-600" />
        <StatCard title="Pending Requests" value={data.pendingRequests} icon={ClipboardList} iconClass="bg-yellow-100 text-yellow-600" />
        <StatCard title="Active Offers" value={data.activeOffers} icon={ArrowLeftRight} iconClass="bg-blue-100 text-blue-600" />
        <StatCard title="Transfers This Month" value={data.transfersThisMonth} icon={TrendingUp} iconClass="bg-green-100 text-green-600" />
      </div>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        <RequestTrendChart data={data.requestTrend} title="Request Trend (Last 30 Days)" />
        <BloodAvailabilityChart data={data.inventoryByBloodType} title="Current Inventory by Blood Type" />
      </div>
    </div>
  );
}
