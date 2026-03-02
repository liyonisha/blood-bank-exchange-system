"use client";

import { useState } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { Plus, Search } from "lucide-react";
import toast from "react-hot-toast";
import api from "@/lib/axios";
import Table from "@/components/ui/Table";
import Badge from "@/components/ui/Badge";
import ActionMenu from "@/components/ui/ActionMenu";
import Modal from "@/components/ui/Modal";
import ConfirmDelete from "@/components/ui/ConfirmDelete";
import FormField from "@/components/ui/FormField";
import Pagination from "@/components/ui/Pagination";
import { PageSpinner } from "@/components/ui/Spinner";
import { BloodRequestDto, BloodType, ComponentType, PagedResult } from "@/types";
import { BLOOD_TYPE_LABELS, STATUS_COLORS, formatDate } from "@/lib/utils";

const BLOOD_TYPES: BloodType[] = [
  "APositive","ANegative","BPositive","BNegative",
  "ABPositive","ABNegative","OPositive","ONegative",
];
const COMPONENT_TYPES: ComponentType[] = [
  "WholeBlood","RedBloodCells","Plasma","Platelets","Cryoprecipitate",
];
const PRIORITY_LEVELS = ["Normal", "Urgent", "Critical"];

const schema = z.object({
  hospitalId:    z.string().uuid("Select a hospital"),
  bloodType:     z.string().min(1, "Required"),
  componentType: z.string().min(1, "Required"),
  unitsNeeded:   z.coerce.number().min(1, "At least 1 unit"),
  priorityLevel: z.string().min(1, "Required"),
});
type FormData = z.infer<typeof schema>;

type ModalMode = "create" | "view" | null;

export default function AdminRequestsPage() {
  const qc = useQueryClient();
  const [search, setSearch]         = useState("");
  const [page, setPage]             = useState(1);
  const [mode, setMode]             = useState<ModalMode>(null);
  const [selected, setSelected]     = useState<BloodRequestDto | null>(null);
  const [cancelTarget, setCancelTarget] = useState<BloodRequestDto | null>(null);

  const { data, isLoading } = useQuery<PagedResult<BloodRequestDto>>({
    queryKey: ["admin", "requests", page, search],
    queryFn: async () => {
      const res = await api.get<PagedResult<BloodRequestDto>>("/blood-requests", {
        params: { pageNumber: page, pageSize: 15 },
      });
      return res.data;
    },
  });

  const { data: hospitals } = useQuery<{ items: { id: string; name: string }[] }>({
    queryKey: ["hospitals-list"],
    queryFn: async () => {
      const res = await api.get("/hospitals", { params: { pageSize: 200 } });
      return res.data;
    },
  });

  const { register, handleSubmit, reset, formState: { errors, isSubmitting } } =
    useForm<FormData>({ resolver: zodResolver(schema) });

  const createMutation = useMutation({
    mutationFn: (body: FormData) => api.post("/blood-requests", body),
    onSuccess: () => {
      toast.success("Blood request created");
      qc.invalidateQueries({ queryKey: ["admin", "requests"] });
      closeModal();
    },
    onError: () => toast.error("Failed to create request"),
  });

  const cancelMutation = useMutation({
    mutationFn: (id: string) =>
      api.put(`/blood-requests/${id}/cancel`),
    onSuccess: () => {
      toast.success("Request cancelled");
      qc.invalidateQueries({ queryKey: ["admin", "requests"] });
      setCancelTarget(null);
    },
    onError: () => toast.error("Failed to cancel request"),
  });

  const openCreate = () => { reset({}); setMode("create"); };
  const closeModal = () => { setMode(null); setSelected(null); reset({}); };

  const onSubmit = (data: FormData) => createMutation.mutate(data);

  const statusBadgeVariant = (s: string): "success" | "warning" | "danger" | "info" | "gray" => {
    if (s === "Fulfilled") return "success";
    if (s === "Pending" || s === "PartiallyFulfilled") return "warning";
    if (s === "Cancelled" || s === "Expired") return "gray";
    return "info";
  };

  const columns = [
    {
      key: "hospitalName", header: "Hospital",
      render: (r: BloodRequestDto) => <span className="font-medium text-gray-900">{r.hospitalName}</span>,
    },
    {
      key: "bloodType", header: "Blood",
      render: (r: BloodRequestDto) => (
        <span className="inline-flex items-center justify-center w-10 h-7 rounded-lg bg-red-50 text-blood-700 font-bold text-xs border border-red-200">
          {BLOOD_TYPE_LABELS[r.bloodType] ?? r.bloodType}
        </span>
      ),
    },
    { key: "componentType",   header: "Component" },
    { key: "unitsNeeded",     header: "Units",      render: (r: BloodRequestDto) => `${r.unitsFulfilled}/${r.unitsNeeded}` },
    {
      key: "priorityLevel", header: "Priority",
      render: (r: BloodRequestDto) => (
        <span className={`badge ${r.priorityLevel === "Critical" ? "bg-red-100 text-red-800" : r.priorityLevel === "Urgent" ? "bg-yellow-100 text-yellow-800" : "bg-green-100 text-green-800"}`}>
          {r.priorityLevel}
        </span>
      ),
    },
    {
      key: "status", header: "Status",
      render: (r: BloodRequestDto) => <Badge variant={statusBadgeVariant(r.status)}>{r.status}</Badge>,
    },
    {
      key: "createdAt", header: "Created",
      render: (r: BloodRequestDto) => formatDate(r.createdAt),
    },
    {
      key: "actions", header: "Actions",
      render: (r: BloodRequestDto) => (
        <ActionMenu
          onView={() => { setSelected(r); setMode("view"); }}
          onDelete={r.status === "Pending" ? () => setCancelTarget(r) : undefined}
        />
      ),
    },
  ];

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Blood Requests</h2>
          <p className="text-sm text-gray-500 mt-0.5">{data?.totalCount ?? 0} total requests</p>
        </div>
        <button className="btn-primary" onClick={openCreate}>
          <Plus className="h-4 w-4" /> New Request
        </button>
      </div>

      <div className="relative max-w-sm">
        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-gray-400" />
        <input value={search} onChange={(e) => { setSearch(e.target.value); setPage(1); }} placeholder="Search…" className="input pl-9" />
      </div>

      {isLoading ? <PageSpinner /> : (
        <>
          <Table columns={columns} data={data?.items ?? []} keyField="id" emptyMessage="No blood requests" />
          <Pagination page={page} totalPages={data?.totalPages ?? 1} onPageChange={setPage} />
        </>
      )}

      {/* Create Modal */}
      <Modal open={mode === "create"} onClose={closeModal} title="New Blood Request" size="md">
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <FormField label="Hospital" error={errors.hospitalId?.message} required>
            <select {...register("hospitalId")} className="input">
              <option value="">Select hospital…</option>
              {(hospitals?.items ?? []).map(h => (
                <option key={h.id} value={h.id}>{h.name}</option>
              ))}
            </select>
          </FormField>
          <div className="grid grid-cols-2 gap-4">
            <FormField label="Blood Type" error={errors.bloodType?.message} required>
              <select {...register("bloodType")} className="input">
                <option value="">Select…</option>
                {BLOOD_TYPES.map(bt => <option key={bt} value={bt}>{BLOOD_TYPE_LABELS[bt]}</option>)}
              </select>
            </FormField>
            <FormField label="Component Type" error={errors.componentType?.message} required>
              <select {...register("componentType")} className="input">
                <option value="">Select…</option>
                {COMPONENT_TYPES.map(ct => <option key={ct} value={ct}>{ct}</option>)}
              </select>
            </FormField>
            <FormField label="Units Needed" error={errors.unitsNeeded?.message} required>
              <input {...register("unitsNeeded")} type="number" min={1} className="input" />
            </FormField>
            <FormField label="Priority" error={errors.priorityLevel?.message} required>
              <select {...register("priorityLevel")} className="input">
                <option value="">Select…</option>
                {PRIORITY_LEVELS.map(p => <option key={p} value={p}>{p}</option>)}
              </select>
            </FormField>
          </div>
          <div className="flex justify-end gap-3 pt-2 border-t">
            <button type="button" onClick={closeModal} className="btn-secondary">Cancel</button>
            <button type="submit" disabled={isSubmitting || createMutation.isPending} className="btn-primary">
              {isSubmitting ? "Creating…" : "Create Request"}
            </button>
          </div>
        </form>
      </Modal>

      {/* View Modal */}
      <Modal open={mode === "view"} onClose={closeModal} title="Request Details" size="md">
        {selected && (
          <dl className="space-y-3">
            {[
              ["Hospital",      selected.hospitalName],
              ["Blood Type",    BLOOD_TYPE_LABELS[selected.bloodType] ?? selected.bloodType],
              ["Component",     selected.componentType],
              ["Units Needed",  selected.unitsNeeded],
              ["Fulfilled",     selected.unitsFulfilled],
              ["Priority",      selected.priorityLevel],
              ["Status",        selected.status],
              ["Created",       formatDate(selected.createdAt)],
              ["Updated",       formatDate(selected.updatedAt)],
            ].map(([k, v]) => (
              <div key={String(k)} className="flex justify-between border-b pb-2 last:border-0 text-sm">
                <dt className="text-gray-500 font-medium">{k}</dt>
                <dd className="text-gray-900 font-semibold">{String(v ?? "—")}</dd>
              </div>
            ))}
          </dl>
        )}
      </Modal>

      {/* Cancel Confirm */}
      <ConfirmDelete
        open={!!cancelTarget}
        onClose={() => setCancelTarget(null)}
        onConfirm={() => cancelTarget && cancelMutation.mutate(cancelTarget.id)}
        isDeleting={cancelMutation.isPending}
        title="Cancel Request"
        message={`Cancel blood request for "${BLOOD_TYPE_LABELS[cancelTarget?.bloodType ?? "APositive"]}" from "${cancelTarget?.hospitalName}"?`}
      />
    </div>
  );
}
