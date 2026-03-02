"use client";

import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import api from "@/lib/axios";
import Table from "@/components/ui/Table";
import Badge from "@/components/ui/Badge";
import { PageSpinner } from "@/components/ui/Spinner";
import { BLOOD_TYPE_LABELS, formatDateTime } from "@/lib/utils";

interface TransferDto {
  id: string;
  fromHospitalName: string;
  toHospitalName: string;
  bloodType: string;
  componentType: string;
  unitsTransferred: number;
  status: string;
  transferredAt: string;
}

export default function HospitalTransfersPage() {
  const [page, setPage] = useState(1);

  const { data, isLoading } = useQuery<{ items: TransferDto[]; totalPages: number }>({
    queryKey: ["hospital", "transfers", page],
    queryFn: async () => {
      const res = await api.get("/transfers/my-hospital", { params: { pageNumber: page, pageSize: 15 } });
      return res.data;
    },
  });

  const columns = [
    { key: "fromHospitalName", header: "From",       render: (r: TransferDto) => <span className="font-medium">{r.fromHospitalName}</span> },
    { key: "toHospitalName",   header: "To",         render: (r: TransferDto) => <span className="font-medium">{r.toHospitalName}</span> },
    { key: "bloodType",        header: "Blood Type", render: (r: TransferDto) => (
      <span className="font-bold text-blood-700">{BLOOD_TYPE_LABELS[r.bloodType] ?? r.bloodType}</span>
    )},
    { key: "componentType", header: "Component" },
    { key: "unitsTransferred", header: "Units" },
    { key: "status", header: "Status", render: (r: TransferDto) => (
      <Badge variant={r.status === "Completed" ? "success" : "warning"}>{r.status}</Badge>
    )},
    { key: "transferredAt", header: "Date", render: (r: TransferDto) => formatDateTime(r.transferredAt) },
  ];

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Blood Transfers</h2>
          <p className="text-sm text-gray-500">Incoming and outgoing transfers</p>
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
