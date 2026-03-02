"use client";

import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { Search } from "lucide-react";
import api from "@/lib/axios";
import Table from "@/components/ui/Table";
import ActionMenu from "@/components/ui/ActionMenu";
import Modal from "@/components/ui/Modal";
import Pagination from "@/components/ui/Pagination";
import { PageSpinner } from "@/components/ui/Spinner";
import { PagedResult } from "@/types";
import { formatDateTime } from "@/lib/utils";

interface AuditLog {
  id: string;
  userId?: string;
  action: string;
  entityName: string;
  entityId: string;
  oldValues?: string;
  newValues?: string;
  ipAddress?: string;
  createdAt: string;
}

export default function AdminAuditLogPage() {
  const [page, setPage]             = useState(1);
  const [search, setSearch]         = useState("");
  const [viewTarget, setViewTarget] = useState<AuditLog | null>(null);

  const { data, isLoading } = useQuery<PagedResult<AuditLog>>({
    queryKey: ["admin", "audit-logs", page],
    queryFn: async () => {
      const res = await api.get<PagedResult<AuditLog>>("/admin/audit-logs", {
        params: { pageNumber: page, pageSize: 20 },
      });
      return res.data;
    },
  });

  const filtered = (data?.items ?? []).filter(l =>
    !search ||
    l.action.toLowerCase().includes(search.toLowerCase()) ||
    l.entityName.toLowerCase().includes(search.toLowerCase()) ||
    (l.userId ?? "").toLowerCase().includes(search.toLowerCase())
  );

  const columns = [
    {
      key: "action", header: "Action",
      render: (r: AuditLog) => <span className="font-medium text-gray-900">{r.action}</span>,
    },
    { key: "entityName", header: "Entity" },
    {
      key: "entityId", header: "Entity ID",
      render: (r: AuditLog) => <span className="font-mono text-xs text-gray-500">{r.entityId.slice(0, 8)}…</span>,
    },
    {
      key: "userId", header: "User",
      render: (r: AuditLog) => <span className="text-xs text-gray-500">{r.userId ? r.userId.slice(0, 8) + "…" : "System"}</span>,
    },
    {
      key: "ipAddress", header: "IP",
      render: (r: AuditLog) => <span className="text-xs text-gray-500">{r.ipAddress ?? "—"}</span>,
    },
    {
      key: "createdAt", header: "Time",
      render: (r: AuditLog) => <span className="text-xs text-gray-500">{formatDateTime(r.createdAt)}</span>,
    },
    {
      key: "actions", header: "Actions",
      render: (r: AuditLog) => <ActionMenu onView={() => setViewTarget(r)} />,
    },
  ];

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Audit Log</h2>
          <p className="text-sm text-gray-500 mt-0.5">{data?.totalCount ?? 0} total entries</p>
        </div>
      </div>

      <div className="relative max-w-sm">
        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-gray-400" />
        <input value={search} onChange={(e) => setSearch(e.target.value)} placeholder="Filter logs…" className="input pl-9" />
      </div>

      {isLoading ? <PageSpinner /> : (
        <>
          <Table columns={columns} data={filtered} keyField="id" emptyMessage="No audit log entries" />
          <Pagination page={page} totalPages={data?.totalPages ?? 1} onPageChange={setPage} />
        </>
      )}

      {/* View Detail Modal */}
      <Modal open={!!viewTarget} onClose={() => setViewTarget(null)} title="Audit Log Detail" size="lg">
        {viewTarget && (
          <div className="space-y-4">
            <dl className="space-y-2">
              {[
                ["Action",    viewTarget.action],
                ["Entity",    viewTarget.entityName],
                ["Entity ID", viewTarget.entityId],
                ["User ID",   viewTarget.userId ?? "System"],
                ["IP Address",viewTarget.ipAddress ?? "—"],
                ["Time",      formatDateTime(viewTarget.createdAt)],
              ].map(([k, v]) => (
                <div key={k} className="flex gap-4 border-b pb-2 last:border-0 text-sm">
                  <dt className="w-28 shrink-0 text-gray-500 font-medium">{k}</dt>
                  <dd className="text-gray-900 font-mono break-all">{v}</dd>
                </div>
              ))}
            </dl>
            {viewTarget.oldValues && (
              <div>
                <p className="text-xs font-semibold text-gray-500 mb-1">Old Values</p>
                <pre className="rounded-lg bg-gray-100 p-3 text-xs overflow-auto max-h-40">
                  {JSON.stringify(JSON.parse(viewTarget.oldValues), null, 2)}
                </pre>
              </div>
            )}
            {viewTarget.newValues && (
              <div>
                <p className="text-xs font-semibold text-gray-500 mb-1">New Values</p>
                <pre className="rounded-lg bg-blue-50 p-3 text-xs overflow-auto max-h-40">
                  {JSON.stringify(JSON.parse(viewTarget.newValues), null, 2)}
                </pre>
              </div>
            )}
          </div>
        )}
      </Modal>
    </div>
  );
}
