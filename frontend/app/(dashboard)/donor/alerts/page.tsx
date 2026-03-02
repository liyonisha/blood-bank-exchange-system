"use client";

import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { Bell, CheckCircle, XCircle, Clock, Droplets } from "lucide-react";
import toast from "react-hot-toast";
import api from "@/lib/axios";
import { PageSpinner } from "@/components/ui/Spinner";
import { cn } from "@/lib/utils";

interface DonorAlertDto {
  id: string;
  bloodRequestId: string;
  hospitalName: string;
  bloodType: string;
  componentType: string;
  priorityLevel: string;
  sentAt: string;
  channel: string;
  response: "Pending" | "Accepted" | "Declined";
  respondedAt?: string;
}

const PRIORITY_COLORS: Record<string, string> = {
  Emergency: "bg-red-100 text-red-700 border-red-200",
  Critical:  "bg-orange-100 text-orange-700 border-orange-200",
  Urgent:    "bg-yellow-100 text-yellow-700 border-yellow-200",
  Routine:   "bg-blue-100 text-blue-700 border-blue-200",
};

const BLOOD_LABELS: Record<string, string> = {
  APositive: "A+", ANegative: "A-", BPositive: "B+", BNegative: "B-",
  ABPositive: "AB+", ABNegative: "AB-", OPositive: "O+", ONegative: "O-",
};

function formatDateTime(d?: string | null) {
  if (!d) return "—";
  const local = d.endsWith("Z") ? d.slice(0, -1) : d;
  return new Date(local).toLocaleString("en-US", {
    year: "numeric", month: "short", day: "numeric",
    hour: "2-digit", minute: "2-digit",
  });
}

function ResponseBadge({ response }: { response: string }) {
  if (response === "Accepted")
    return <span className="inline-flex items-center gap-1 text-xs font-medium text-green-700 bg-green-100 px-2 py-0.5 rounded-full"><CheckCircle className="h-3 w-3" /> Accepted</span>;
  if (response === "Declined")
    return <span className="inline-flex items-center gap-1 text-xs font-medium text-red-700 bg-red-100 px-2 py-0.5 rounded-full"><XCircle className="h-3 w-3" /> Declined</span>;
  return <span className="inline-flex items-center gap-1 text-xs font-medium text-yellow-700 bg-yellow-100 px-2 py-0.5 rounded-full"><Clock className="h-3 w-3" /> Pending</span>;
}

export default function DonorAlertsPage() {
  const qc = useQueryClient();

  const { data, isLoading } = useQuery<DonorAlertDto[]>({
    queryKey: ["donor", "alerts"],
    queryFn: async () => {
      const res = await api.get<DonorAlertDto[]>("/donors/alerts");
      return res.data ?? [];
    },
  });

  const respondMutation = useMutation({
    mutationFn: ({ id, response }: { id: string; response: "Accepted" | "Declined" }) =>
      api.put(`/donors/alerts/${id}/respond`, { response }),
    onSuccess: (_, vars) => {
      toast.success(`Alert ${vars.response.toLowerCase()} successfully`);
      qc.invalidateQueries({ queryKey: ["donor", "alerts"] });
    },
    onError: () => toast.error("Failed to respond to alert"),
  });

  const pending = (data ?? []).filter(a => a.response === "Pending");
  const responded = (data ?? []).filter(a => a.response !== "Pending");

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-xl font-bold text-gray-900">Alerts & Notifications</h2>
          <p className="text-sm text-gray-500">Blood donation requests sent to you</p>
        </div>
        {pending.length > 0 && (
          <span className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full text-sm font-medium bg-blood-100 text-blood-700">
            <Bell className="h-4 w-4" /> {pending.length} pending
          </span>
        )}
      </div>

      {isLoading ? <PageSpinner /> : (
        <>
          {/* Pending alerts */}
          {pending.length > 0 && (
            <div className="space-y-3">
              <h3 className="text-sm font-semibold text-gray-700">Awaiting Response ({pending.length})</h3>
              {pending.map(alert => (
                <div key={alert.id} className="bg-white rounded-xl border border-blood-200 shadow-sm p-5">
                  <div className="flex items-start justify-between gap-3 mb-3">
                    <div className="flex items-center gap-3">
                      <div className="h-10 w-10 rounded-full bg-blood-100 flex items-center justify-center shrink-0">
                        <Droplets className="h-5 w-5 text-blood-600" />
                      </div>
                      <div>
                        <p className="font-semibold text-gray-900 text-sm">{alert.hospitalName}</p>
                        <p className="text-xs text-gray-500">{formatDateTime(alert.sentAt)}</p>
                      </div>
                    </div>
                    <span className={cn("text-xs font-semibold px-2.5 py-1 rounded-full border", PRIORITY_COLORS[alert.priorityLevel] ?? "bg-gray-100 text-gray-600")}>
                      {alert.priorityLevel}
                    </span>
                  </div>

                  <div className="grid grid-cols-2 gap-2 mb-4 text-sm">
                    <div className="bg-gray-50 rounded-lg px-3 py-2">
                      <p className="text-xs text-gray-400 mb-0.5">Blood Type</p>
                      <p className="font-bold text-blood-700">{BLOOD_LABELS[alert.bloodType] ?? alert.bloodType}</p>
                    </div>
                    <div className="bg-gray-50 rounded-lg px-3 py-2">
                      <p className="text-xs text-gray-400 mb-0.5">Component</p>
                      <p className="font-medium text-gray-800">{alert.componentType}</p>
                    </div>
                  </div>

                  <div className="flex gap-2">
                    <button
                      onClick={() => respondMutation.mutate({ id: alert.id, response: "Accepted" })}
                      disabled={respondMutation.isPending}
                      className="flex-1 flex items-center justify-center gap-2 py-2 rounded-lg bg-green-600 hover:bg-green-700 text-white text-sm font-medium transition disabled:opacity-50"
                    >
                      <CheckCircle className="h-4 w-4" /> Accept
                    </button>
                    <button
                      onClick={() => respondMutation.mutate({ id: alert.id, response: "Declined" })}
                      disabled={respondMutation.isPending}
                      className="flex-1 flex items-center justify-center gap-2 py-2 rounded-lg border border-red-200 text-red-600 hover:bg-red-50 text-sm font-medium transition disabled:opacity-50"
                    >
                      <XCircle className="h-4 w-4" /> Decline
                    </button>
                  </div>
                </div>
              ))}
            </div>
          )}

          {/* Past responses */}
          {responded.length > 0 && (
            <div className="space-y-2">
              <h3 className="text-sm font-semibold text-gray-700">Past Alerts ({responded.length})</h3>
              {responded.map(alert => (
                <div key={alert.id} className="bg-white rounded-xl border border-gray-100 shadow-sm p-4 flex items-center gap-4 opacity-80">
                  <div className="h-9 w-9 rounded-full bg-gray-100 flex items-center justify-center shrink-0">
                    <Droplets className="h-4 w-4 text-gray-400" />
                  </div>
                  <div className="flex-1 min-w-0">
                    <p className="text-sm font-medium text-gray-800">{alert.hospitalName}</p>
                    <p className="text-xs text-gray-400">
                      {BLOOD_LABELS[alert.bloodType] ?? alert.bloodType} · {alert.componentType} · {formatDateTime(alert.sentAt)}
                    </p>
                  </div>
                  <ResponseBadge response={alert.response} />
                </div>
              ))}
            </div>
          )}

          {/* Empty state */}
          {(data ?? []).length === 0 && (
            <div className="py-20 text-center">
              <Bell className="h-10 w-10 text-gray-200 mx-auto mb-3" />
              <p className="text-gray-500 font-medium">No alerts yet</p>
              <p className="text-sm text-gray-400 mt-1">You&apos;ll be notified when a hospital needs your blood type</p>
            </div>
          )}
        </>
      )}
    </div>
  );
}
