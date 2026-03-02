"use client";

import { useState } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import toast from "react-hot-toast";
import api from "@/lib/axios";
import Table from "@/components/ui/Table";
import { PageSpinner } from "@/components/ui/Spinner";
import { ExchangeOfferDto, PagedResult } from "@/types";
import { BLOOD_TYPE_LABELS, STATUS_COLORS, formatDate } from "@/lib/utils";
import { cn } from "@/lib/utils";
import { CheckCircle, XCircle } from "lucide-react";

export default function HospitalOffersPage() {
  const qc = useQueryClient();
  const [page, setPage] = useState(1);

  const { data, isLoading } = useQuery<PagedResult<ExchangeOfferDto>>({
    queryKey: ["hospital", "offers", page],
    queryFn: async () => {
      const res = await api.get<PagedResult<ExchangeOfferDto>>("/offers/my-hospital", {
        params: { pageNumber: page, pageSize: 15 },
      });
      return res.data;
    },
  });

  const accept = useMutation({
    mutationFn: (id: string) => api.put(`/offers/${id}/accept`),
    onSuccess: () => { toast.success("Offer accepted"); qc.invalidateQueries({ queryKey: ["hospital", "offers"] }); },
    onError: () => toast.error("Failed to accept offer"),
  });

  const reject = useMutation({
    mutationFn: (id: string) => api.put(`/offers/${id}/reject`),
    onSuccess: () => { toast.success("Offer rejected"); qc.invalidateQueries({ queryKey: ["hospital", "offers"] }); },
    onError: () => toast.error("Failed to reject offer"),
  });

  const columns = [
    { key: "offeringHospitalName", header: "Offering Hospital", render: (r: ExchangeOfferDto) => <span className="font-medium">{r.offeringHospitalName}</span> },
    { key: "bloodType", header: "Blood Type", render: (r: ExchangeOfferDto) => (
      <span className="font-bold text-blood-700">{BLOOD_TYPE_LABELS[r.bloodType] ?? r.bloodType}</span>
    )},
    { key: "unitsOffered", header: "Units" },
    { key: "status", header: "Status", render: (r: ExchangeOfferDto) => (
      <span className={cn("badge", STATUS_COLORS[r.status])}>{r.status}</span>
    )},
    { key: "createdAt", header: "Date", render: (r: ExchangeOfferDto) => formatDate(r.createdAt) },
    { key: "actions", header: "Actions", render: (r: ExchangeOfferDto) => r.status === "Pending" ? (
      <div className="flex items-center gap-2">
        <button onClick={() => accept.mutate(r.id)} className="text-green-600 hover:text-green-800 p-1 rounded" title="Accept">
          <CheckCircle className="h-4 w-4" />
        </button>
        <button onClick={() => reject.mutate(r.id)} className="text-red-600 hover:text-red-800 p-1 rounded" title="Reject">
          <XCircle className="h-4 w-4" />
        </button>
      </div>
    ) : null },
  ];

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Exchange Offers</h2>
          <p className="text-sm text-gray-500">Blood exchange offers from other hospitals</p>
        </div>
      </div>
      {isLoading ? <PageSpinner /> : (
        <>
          <Table columns={columns} data={data?.items ?? []} keyField="id" />
          {data && data.totalPages > 1 && (
            <div className="flex justify-end gap-2">
              <button disabled={page === 1} onClick={() => setPage(p => p - 1)} className="btn-secondary px-3 py-1.5 text-xs">Prev</button>
              <span className="text-sm text-gray-500 self-center">{page} / {data.totalPages}</span>
              <button disabled={page === data.totalPages} onClick={() => setPage(p => p + 1)} className="btn-secondary px-3 py-1.5 text-xs">Next</button>
            </div>
          )}
        </>
      )}
    </div>
  );
}
