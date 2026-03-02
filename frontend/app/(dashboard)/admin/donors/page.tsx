"use client";

import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { Search } from "lucide-react";
import api from "@/lib/axios";
import Table from "@/components/ui/Table";
import Badge from "@/components/ui/Badge";
import ActionMenu from "@/components/ui/ActionMenu";
import Modal from "@/components/ui/Modal";
import Pagination from "@/components/ui/Pagination";
import { PageSpinner } from "@/components/ui/Spinner";
import { DonorDto, PagedResult, BloodType } from "@/types";
import { BLOOD_TYPE_LABELS, formatDate } from "@/lib/utils";

const BLOOD_TYPES: BloodType[] = [
  "APositive","ANegative","BPositive","BNegative",
  "ABPositive","ABNegative","OPositive","ONegative",
];

const availabilityVariant = (s: string) => {
  if (s === "Available") return "success";
  if (s === "OnCooldown") return "warning";
  return "gray";
};

export default function AdminDonorsPage() {
  const [search, setSearch]         = useState("");
  const [bloodFilter, setBloodFilter] = useState("");
  const [page, setPage]             = useState(1);
  const [viewTarget, setViewTarget] = useState<DonorDto | null>(null);

  const { data, isLoading } = useQuery<PagedResult<DonorDto>>({
    queryKey: ["admin", "donors", page, search, bloodFilter],
    queryFn: async () => {
      const res = await api.get<PagedResult<DonorDto>>("/admin/donors", {
        params: { pageNumber: page, pageSize: 15, search: search || undefined, bloodType: bloodFilter || undefined },
      });
      return res.data;
    },
  });

  const columns = [
    {
      key: "fullName", header: "Donor",
      render: (r: DonorDto) => <span className="font-medium text-gray-900">{r.fullName}</span>,
    },
    {
      key: "bloodType", header: "Blood Type",
      render: (r: DonorDto) => (
        <span className="inline-flex items-center justify-center w-10 h-7 rounded-lg bg-red-50 text-blood-700 font-bold text-xs border border-red-200">
          {BLOOD_TYPE_LABELS[r.bloodType] ?? r.bloodType}
        </span>
      ),
    },
    { key: "age", header: "Age", render: (r: DonorDto) => `${r.age} yrs` },
    {
      key: "availabilityStatus", header: "Status",
      render: (r: DonorDto) => (
        <Badge variant={availabilityVariant(r.availabilityStatus)}>
          {r.availabilityStatus}
        </Badge>
      ),
    },
    { key: "totalDonations", header: "Donations", render: (r: DonorDto) => r.totalDonations },
    {
      key: "badge", header: "Badge",
      render: (r: DonorDto) => <span className="text-xs font-semibold text-amber-700">{r.badge}</span>,
    },
    {
      key: "nextEligibleDate", header: "Next Eligible",
      render: (r: DonorDto) => formatDate(r.nextEligibleDate),
    },
    {
      key: "actions", header: "Actions",
      render: (r: DonorDto) => <ActionMenu onView={() => setViewTarget(r)} />,
    },
  ];

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Donors</h2>
          <p className="text-sm text-gray-500 mt-0.5">{data?.totalCount ?? 0} registered donors</p>
        </div>
      </div>

      {/* Filters */}
      <div className="flex flex-wrap gap-3">
        <div className="relative flex-1 min-w-[200px] max-w-sm">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-gray-400" />
          <input
            value={search}
            onChange={(e) => { setSearch(e.target.value); setPage(1); }}
            placeholder="Search donors…"
            className="input pl-9"
          />
        </div>
        <select
          value={bloodFilter}
          onChange={(e) => { setBloodFilter(e.target.value); setPage(1); }}
          className="input w-36"
        >
          <option value="">All Blood Types</option>
          {BLOOD_TYPES.map(bt => (
            <option key={bt} value={bt}>{BLOOD_TYPE_LABELS[bt]}</option>
          ))}
        </select>
      </div>

      {isLoading ? <PageSpinner /> : (
        <>
          <Table columns={columns} data={data?.items ?? []} keyField="id" emptyMessage="No donors found" />
          <Pagination page={page} totalPages={data?.totalPages ?? 1} onPageChange={setPage} />
        </>
      )}

      {/* View Modal */}
      <Modal open={!!viewTarget} onClose={() => setViewTarget(null)} title="Donor Details" size="md">
        {viewTarget && (
          <dl className="space-y-3">
            {[
              ["Full Name",       viewTarget.fullName],
              ["Blood Type",      BLOOD_TYPE_LABELS[viewTarget.bloodType] ?? viewTarget.bloodType],
              ["Age",             `${viewTarget.age} years`],
              ["Status",         viewTarget.availabilityStatus],
              ["Total Donations", viewTarget.totalDonations],
              ["Donor Points",   viewTarget.donorPoints],
              ["Badge",          viewTarget.badge],
              ["Eligible",       viewTarget.isEligible ? "Yes" : "No"],
              ["Next Eligible",  formatDate(viewTarget.nextEligibleDate)],
              ["Notification",   viewTarget.preferredNotificationChannel],
              ["Opted Out",      viewTarget.optedOutOfAlerts ? "Yes" : "No"],
            ].map(([k, v]) => (
              <div key={String(k)} className="flex justify-between border-b pb-2 last:border-0 text-sm">
                <dt className="text-gray-500 font-medium">{k}</dt>
                <dd className="text-gray-900 font-semibold text-right">{v ?? "—"}</dd>
              </div>
            ))}
          </dl>
        )}
      </Modal>
    </div>
  );
}
