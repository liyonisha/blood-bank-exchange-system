"use client";

import { useState, useEffect } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { Search } from "lucide-react";
import toast from "react-hot-toast";
import api from "@/lib/axios";
import Table from "@/components/ui/Table";
import Badge from "@/components/ui/Badge";
import ActionMenu from "@/components/ui/ActionMenu";
import Modal from "@/components/ui/Modal";
import FormField from "@/components/ui/FormField";
import Pagination from "@/components/ui/Pagination";
import { PageSpinner } from "@/components/ui/Spinner";
import { BloodInventoryDto, BloodType, ComponentType, PagedResult } from "@/types";
import { BLOOD_TYPE_LABELS, formatDate } from "@/lib/utils";

const BLOOD_TYPES: BloodType[] = [
  "APositive","ANegative","BPositive","BNegative",
  "ABPositive","ABNegative","OPositive","ONegative",
];
const COMPONENT_TYPES: ComponentType[] = [
  "WholeBlood","RedBloodCells","Plasma","Platelets","Cryoprecipitate",
];

const updateSchema = z.object({
  unitsToAdd:   z.coerce.number(),
  newThreshold: z.coerce.number().optional(),
});
type UpdateForm = z.infer<typeof updateSchema>;

export default function AdminInventoryPage() {
  const qc = useQueryClient();
  const [search, setSearch]         = useState("");
  const [page, setPage]             = useState(1);
  const [editTarget, setEditTarget] = useState<BloodInventoryDto | null>(null);
  const [viewTarget, setViewTarget] = useState<BloodInventoryDto | null>(null);

  // Select a hospital to view inventory
  const [hospitalId, setHospitalId] = useState<string>("");

  const { data: hospitals } = useQuery<{ items: { id: string; name: string }[] }>({
    queryKey: ["hospitals-list"],
    queryFn: async () => {
      const res = await api.get("/hospitals", { params: { pageSize: 200 } });
      return res.data;
    },
  });

  // Auto-select first hospital when list loads
  useEffect(() => {
    if (hospitals?.items.length && !hospitalId) {
      setHospitalId(hospitals.items[0].id);
    }
  }, [hospitals, hospitalId]);

  const { data: inventoryData, isLoading } = useQuery<BloodInventoryDto[]>({
    queryKey: ["admin", "inventory", hospitalId],
    queryFn: async () => {
      if (!hospitalId) return [];
      const res = await api.get<BloodInventoryDto[]>(`/inventory/${hospitalId}`);
      return res.data;
    },
    enabled: !!hospitalId,
  });

  const { register, handleSubmit, reset, formState: { errors, isSubmitting } } =
    useForm<UpdateForm>({ resolver: zodResolver(updateSchema) });

  const updateMutation = useMutation({
    mutationFn: ({ item, body }: { item: BloodInventoryDto; body: UpdateForm }) =>
      api.put(
        `/inventory/${item.hospitalId}/bloodtype/${item.bloodType}/component/${item.componentType}`,
        body
      ),
    onSuccess: () => {
      toast.success("Inventory updated");
      qc.invalidateQueries({ queryKey: ["admin", "inventory"] });
      setEditTarget(null);
      reset({});
    },
    onError: () => toast.error("Failed to update inventory"),
  });

  const openEdit = (item: BloodInventoryDto) => {
    setEditTarget(item);
    reset({ unitsToAdd: 0, newThreshold: item.minimumThreshold });
  };

  const filtered = (inventoryData ?? []).filter(i =>
    !search ||
    i.bloodType.includes(search) ||
    i.componentType.toLowerCase().includes(search.toLowerCase()) ||
    i.hospitalName.toLowerCase().includes(search.toLowerCase())
  );

  const columns = [
    {
      key: "bloodType", header: "Blood Type",
      render: (r: BloodInventoryDto) => (
        <span className="inline-flex items-center justify-center w-10 h-7 rounded-lg bg-red-50 text-blood-700 font-bold text-xs border border-red-200">
          {BLOOD_TYPE_LABELS[r.bloodType] ?? r.bloodType}
        </span>
      ),
    },
    { key: "componentType", header: "Component" },
    {
      key: "quantityUnits", header: "Units",
      render: (r: BloodInventoryDto) => (
        <span className={`font-semibold ${r.isBelowThreshold ? "text-red-600" : "text-green-700"}`}>
          {r.quantityUnits}
        </span>
      ),
    },
    { key: "minimumThreshold", header: "Min Threshold", render: (r: BloodInventoryDto) => r.minimumThreshold },
    {
      key: "isBelowThreshold", header: "Stock",
      render: (r: BloodInventoryDto) => (
        <Badge variant={r.isBelowThreshold ? "danger" : "success"}>
          {r.isBelowThreshold ? "Low" : "OK"}
        </Badge>
      ),
    },
    {
      key: "lastUpdated", header: "Last Updated",
      render: (r: BloodInventoryDto) => formatDate(r.lastUpdated),
    },
    {
      key: "actions", header: "Actions",
      render: (r: BloodInventoryDto) => (
        <ActionMenu
          onView={() => setViewTarget(r)}
          onEdit={() => openEdit(r)}
        />
      ),
    },
  ];

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Blood Inventory</h2>
          <p className="text-sm text-gray-500 mt-0.5">Monitor and update blood stock levels</p>
        </div>
      </div>

      {/* Hospital Selector */}
      <div className="flex flex-wrap gap-3">
        <select
          value={hospitalId}
          onChange={(e) => setHospitalId(e.target.value)}
          className="input w-64"
        >
          <option value="">Select hospital…</option>
          {(hospitals?.items ?? []).map(h => (
            <option key={h.id} value={h.id}>{h.name}</option>
          ))}
        </select>
        <div className="relative flex-1 min-w-[200px] max-w-sm">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-gray-400" />
          <input
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Filter by blood type or component…"
            className="input pl-9"
          />
        </div>
      </div>

      {isLoading ? <PageSpinner /> : (
        <Table columns={columns} data={filtered} keyField="id" emptyMessage="No inventory records. Select a hospital." />
      )}

      {/* Edit Modal */}
      <Modal open={!!editTarget} onClose={() => setEditTarget(null)} title="Update Inventory" size="sm">
        {editTarget && (
          <form onSubmit={handleSubmit((d) => updateMutation.mutate({ item: editTarget, body: d }))} className="space-y-4">
            <div className="rounded-lg bg-gray-50 p-3 text-sm text-gray-700">
              <strong>{BLOOD_TYPE_LABELS[editTarget.bloodType]}</strong> — {editTarget.componentType}
              <br />Current stock: <strong>{editTarget.quantityUnits}</strong> units
            </div>
            <FormField label="Units to Add (negative to remove)" error={errors.unitsToAdd?.message} required>
              <input {...register("unitsToAdd")} type="number" className="input" />
            </FormField>
            <FormField label="New Minimum Threshold (optional)" error={errors.newThreshold?.message}>
              <input {...register("newThreshold")} type="number" min={0} className="input" />
            </FormField>
            <div className="flex justify-end gap-3 pt-2 border-t">
              <button type="button" onClick={() => setEditTarget(null)} className="btn-secondary">Cancel</button>
              <button type="submit" disabled={isSubmitting || updateMutation.isPending} className="btn-primary">
                Update
              </button>
            </div>
          </form>
        )}
      </Modal>

      {/* View Modal */}
      <Modal open={!!viewTarget} onClose={() => setViewTarget(null)} title="Inventory Details" size="sm">
        {viewTarget && (
          <dl className="space-y-3">
            {[
              ["Hospital",     viewTarget.hospitalName],
              ["Blood Type",   BLOOD_TYPE_LABELS[viewTarget.bloodType] ?? viewTarget.bloodType],
              ["Component",    viewTarget.componentType],
              ["Units",        viewTarget.quantityUnits],
              ["Min Threshold",viewTarget.minimumThreshold],
              ["Status",       viewTarget.isBelowThreshold ? "⚠ Low Stock" : "✓ Normal"],
              ["Last Updated", formatDate(viewTarget.lastUpdated)],
            ].map(([k, v]) => (
              <div key={String(k)} className="flex justify-between border-b pb-2 last:border-0 text-sm">
                <dt className="text-gray-500 font-medium">{k}</dt>
                <dd className="text-gray-900 font-semibold">{String(v ?? "—")}</dd>
              </div>
            ))}
          </dl>
        )}
      </Modal>
    </div>
  );
}
