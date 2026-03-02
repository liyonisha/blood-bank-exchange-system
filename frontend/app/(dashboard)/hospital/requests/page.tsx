"use client";

import { useState } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { Plus, X } from "lucide-react";
import toast from "react-hot-toast";
import api from "@/lib/axios";
import Table from "@/components/ui/Table";
import { PageSpinner } from "@/components/ui/Spinner";
import { BloodRequestDto, PagedResult } from "@/types";
import { BLOOD_TYPE_LABELS, PRIORITY_COLORS, STATUS_COLORS, formatDate } from "@/lib/utils";
import { cn } from "@/lib/utils";

const BLOOD_TYPES = ["APositive","ANegative","BPositive","BNegative","ABPositive","ABNegative","OPositive","ONegative"];
const PRIORITIES  = ["Routine","Urgent","Critical","Emergency"];
const COMPONENTS  = ["WholeBlood","RedBloodCells","Platelets","Plasma","Cryoprecipitate"];

interface RequestForm {
  bloodType: string;
  componentType: string;
  unitsNeeded: number;
  priorityLevel: string;
  patientName?: string;
  requiredBy?: string;
  notes?: string;
}

export default function HospitalRequestsPage() {
  const qc = useQueryClient();
  const [page, setPage]   = useState(1);
  const [modal, setModal] = useState(false);

  const { data, isLoading } = useQuery<PagedResult<BloodRequestDto>>({
    queryKey: ["hospital", "requests", page],
    queryFn: async () => {
      const res = await api.get<PagedResult<BloodRequestDto>>("/blood-requests/my-hospital", {
        params: { pageNumber: page, pageSize: 15 },
      });
      return res.data;
    },
  });

  const { register, handleSubmit, reset, formState: { isSubmitting } } = useForm<RequestForm>();

  const mutation = useMutation({
    mutationFn: (body: RequestForm) => api.post("/blood-requests", body),
    onSuccess: () => {
      toast.success("Request created");
      qc.invalidateQueries({ queryKey: ["hospital", "requests"] });
      setModal(false);
      reset();
    },
    onError: () => toast.error("Failed to create request"),
  });

  const columns = [
    { key: "bloodType", header: "Blood Type", render: (r: BloodRequestDto) => (
      <span className="font-bold text-blood-700">{BLOOD_TYPE_LABELS[r.bloodType] ?? r.bloodType}</span>
    )},
    { key: "componentType", header: "Component" },
    { key: "unitsNeeded",   header: "Units" },
    { key: "priorityLevel", header: "Priority", render: (r: BloodRequestDto) => (
      <span className={cn("badge", PRIORITY_COLORS[r.priorityLevel])}>{r.priorityLevel}</span>
    )},
    { key: "status", header: "Status", render: (r: BloodRequestDto) => (
      <span className={cn("badge", STATUS_COLORS[r.status])}>{r.status}</span>
    )},
    { key: "patientName", header: "Patient", render: (r: BloodRequestDto) => r.patientName ?? "—" },
    { key: "requiredBy",  header: "Required By", render: (r: BloodRequestDto) => formatDate(r.requiredBy) },
    { key: "createdAt",   header: "Created",     render: (r: BloodRequestDto) => formatDate(r.createdAt) },
  ];

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Blood Requests</h2>
          <p className="text-sm text-gray-500">Manage your hospital's blood requests</p>
        </div>
        <button className="btn-primary" onClick={() => setModal(true)}>
          <Plus className="h-4 w-4" /> New Request
        </button>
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

      {modal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4">
          <div className="w-full max-w-lg rounded-2xl bg-white shadow-xl">
            <div className="flex items-center justify-between border-b px-6 py-4">
              <h3 className="font-semibold text-gray-900">New Blood Request</h3>
              <button onClick={() => setModal(false)} className="text-gray-400 hover:text-gray-600"><X className="h-5 w-5" /></button>
            </div>
            <form onSubmit={handleSubmit((d) => mutation.mutate(d))} className="px-6 py-4 grid grid-cols-2 gap-4">
              <div>
                <label className="label">Blood Type</label>
                <select {...register("bloodType")} className="input">
                  {BLOOD_TYPES.map(t => <option key={t} value={t}>{BLOOD_TYPE_LABELS[t]}</option>)}
                </select>
              </div>
              <div>
                <label className="label">Component</label>
                <select {...register("componentType")} className="input">
                  {COMPONENTS.map(t => <option key={t} value={t}>{t}</option>)}
                </select>
              </div>
              <div>
                <label className="label">Units Needed</label>
                <input {...register("unitsNeeded", { valueAsNumber: true })} type="number" min={1} className="input" />
              </div>
              <div>
                <label className="label">Priority</label>
                <select {...register("priorityLevel")} className="input">
                  {PRIORITIES.map(p => <option key={p} value={p}>{p}</option>)}
                </select>
              </div>
              <div>
                <label className="label">Patient Name</label>
                <input {...register("patientName")} className="input" placeholder="Optional" />
              </div>
              <div>
                <label className="label">Required By</label>
                <input {...register("requiredBy")} type="date" className="input" />
              </div>
              <div className="col-span-2">
                <label className="label">Notes</label>
                <textarea {...register("notes")} rows={2} className="input" placeholder="Optional notes…" />
              </div>
              <div className="col-span-2 flex justify-end gap-3 pt-2">
                <button type="button" onClick={() => setModal(false)} className="btn-secondary">Cancel</button>
                <button type="submit" disabled={isSubmitting} className="btn-primary">Submit Request</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
