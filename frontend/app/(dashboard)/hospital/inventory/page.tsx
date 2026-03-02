"use client";

import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { useState } from "react";
import { useForm } from "react-hook-form";
import toast from "react-hot-toast";
import api from "@/lib/axios";
import Table from "@/components/ui/Table";
import Badge from "@/components/ui/Badge";
import { PageSpinner } from "@/components/ui/Spinner";
import { BloodInventoryDto, PagedResult } from "@/types";
import { BLOOD_TYPE_LABELS, formatDateTime } from "@/lib/utils";
import { Plus, X } from "lucide-react";

const BLOOD_TYPES = ["APositive","ANegative","BPositive","BNegative","ABPositive","ABNegative","OPositive","ONegative"];
const COMPONENT_TYPES = ["WholeBlood","RedBloodCells","Platelets","Plasma","Cryoprecipitate"];

interface InventoryForm {
  bloodType: string;
  componentType: string;
  availableUnits: number;
  criticalThreshold: number;
}

export default function HospitalInventoryPage() {
  const qc = useQueryClient();
  const [showModal, setShowModal] = useState(false);

  const { data, isLoading } = useQuery<PagedResult<BloodInventoryDto>>({
    queryKey: ["hospital", "inventory"],
    queryFn: async () => {
      const res = await api.get<PagedResult<BloodInventoryDto>>("/inventory/my-hospital", { params: { pageSize: 100 } });
      return res.data;
    },
  });

  const { register, handleSubmit, reset, formState: { isSubmitting } } = useForm<InventoryForm>();

  const mutation = useMutation({
    mutationFn: (body: InventoryForm) => api.post("/inventory", body),
    onSuccess: () => {
      toast.success("Inventory updated");
      qc.invalidateQueries({ queryKey: ["hospital", "inventory"] });
      setShowModal(false);
      reset();
    },
    onError: () => toast.error("Failed to update inventory"),
  });

  const columns = [
    { key: "bloodType",     header: "Blood Type",  render: (r: BloodInventoryDto) => (
      <span className="font-bold text-blood-700">{BLOOD_TYPE_LABELS[r.bloodType] ?? r.bloodType}</span>
    )},
    { key: "componentType", header: "Component" },
    { key: "availableUnits", header: "Available",  render: (r: BloodInventoryDto) => (
      <span className={r.isCritical ? "font-bold text-red-600" : "font-semibold"}>{r.availableUnits}</span>
    )},
    { key: "reservedUnits",  header: "Reserved" },
    { key: "criticalThreshold", header: "Threshold" },
    { key: "isCritical", header: "Status", render: (r: BloodInventoryDto) => (
      <Badge variant={r.isCritical ? "danger" : "success"}>{r.isCritical ? "Critical" : "OK"}</Badge>
    )},
    { key: "lastUpdated", header: "Updated", render: (r: BloodInventoryDto) => formatDateTime(r.lastUpdated) },
  ];

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Blood Inventory</h2>
          <p className="text-sm text-gray-500">Manage your hospital's blood stock</p>
        </div>
        <button className="btn-primary" onClick={() => setShowModal(true)}>
          <Plus className="h-4 w-4" /> Add / Update Stock
        </button>
      </div>

      {isLoading ? <PageSpinner /> : (
        <Table columns={columns} data={data?.items ?? []} keyField="id" />
      )}

      {/* Modal */}
      {showModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4">
          <div className="w-full max-w-md rounded-2xl bg-white shadow-xl">
            <div className="flex items-center justify-between border-b px-6 py-4">
              <h3 className="font-semibold text-gray-900">Add / Update Stock</h3>
              <button onClick={() => setShowModal(false)} className="text-gray-400 hover:text-gray-600">
                <X className="h-5 w-5" />
              </button>
            </div>
            <form onSubmit={handleSubmit((d) => mutation.mutate(d))} className="px-6 py-4 space-y-4">
              <div>
                <label className="label">Blood Type</label>
                <select {...register("bloodType")} className="input">
                  {BLOOD_TYPES.map(t => <option key={t} value={t}>{BLOOD_TYPE_LABELS[t]}</option>)}
                </select>
              </div>
              <div>
                <label className="label">Component Type</label>
                <select {...register("componentType")} className="input">
                  {COMPONENT_TYPES.map(t => <option key={t} value={t}>{t}</option>)}
                </select>
              </div>
              <div>
                <label className="label">Available Units</label>
                <input {...register("availableUnits", { valueAsNumber: true })} type="number" min={0} className="input" />
              </div>
              <div>
                <label className="label">Critical Threshold</label>
                <input {...register("criticalThreshold", { valueAsNumber: true })} type="number" min={1} defaultValue={10} className="input" />
              </div>
              <div className="flex justify-end gap-3 pt-2">
                <button type="button" onClick={() => setShowModal(false)} className="btn-secondary">Cancel</button>
                <button type="submit" disabled={isSubmitting} className="btn-primary">Save</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
