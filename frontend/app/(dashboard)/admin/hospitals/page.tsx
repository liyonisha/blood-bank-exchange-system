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
import { HospitalDto, PagedResult } from "@/types";

// ─── Types ────────────────────────────────────────────────────────────────────
interface RegionDto { id: string; name: string; }

const schema = z.object({
  name:         z.string().min(2, "Name is required"),
  address:      z.string().min(2, "Address is required"),
  city:         z.string().min(1, "City is required"),
  regionId:     z.string().uuid("Select a region"),
  contactEmail: z.string().email("Valid email required"),
  contactPhone: z.string().min(5, "Phone is required"),
  latitude:     z.coerce.number().min(-90).max(90),
  longitude:    z.coerce.number().min(-180).max(180),
});
type FormData = z.infer<typeof schema>;

type ModalMode = "create" | "edit" | "view" | null;

// ─── Page ─────────────────────────────────────────────────────────────────────
export default function AdminHospitalsPage() {
  const qc = useQueryClient();
  const [search, setSearch]         = useState("");
  const [page, setPage]             = useState(1);
  const [mode, setMode]             = useState<ModalMode>(null);
  const [selected, setSelected]     = useState<HospitalDto | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<HospitalDto | null>(null);

  // ── Hospitals list ──────────────────────────────────────────────────────────
  const { data, isLoading } = useQuery<PagedResult<HospitalDto>>({
    queryKey: ["admin", "hospitals", page, search],
    queryFn: async () => {
      const res = await api.get<PagedResult<HospitalDto>>("/hospitals", {
        params: { pageNumber: page, pageSize: 15, search },
      });
      return res.data;
    },
  });

  // ── Regions for dropdown ────────────────────────────────────────────────────
  const { data: regions } = useQuery<RegionDto[]>({
    queryKey: ["regions"],
    queryFn: async () => {
      const res = await api.get<{ items: RegionDto[] }>("/hospitals/regions");
      return res.data.items ?? [];
    },
  });

  // ── Form ────────────────────────────────────────────────────────────────────
  const { register, handleSubmit, reset, formState: { errors, isSubmitting } } =
    useForm<FormData>({ resolver: zodResolver(schema) });

  // ── Create ──────────────────────────────────────────────────────────────────
  const createMutation = useMutation({
    mutationFn: (body: FormData) => api.post("/hospitals", body),
    onSuccess: () => {
      toast.success("Hospital created");
      qc.invalidateQueries({ queryKey: ["admin", "hospitals"] });
      closeModal();
    },
    onError: () => toast.error("Failed to create hospital"),
  });

  // ── Update ──────────────────────────────────────────────────────────────────
  const updateMutation = useMutation({
    mutationFn: ({ id, body }: { id: string; body: FormData }) =>
      api.put(`/hospitals/${id}`, body),
    onSuccess: () => {
      toast.success("Hospital updated");
      qc.invalidateQueries({ queryKey: ["admin", "hospitals"] });
      closeModal();
    },
    onError: () => toast.error("Failed to update hospital"),
  });

  // ── Delete ──────────────────────────────────────────────────────────────────
  const deleteMutation = useMutation({
    mutationFn: (id: string) => api.delete(`/hospitals/${id}`),
    onSuccess: () => {
      toast.success("Hospital deleted");
      qc.invalidateQueries({ queryKey: ["admin", "hospitals"] });
      setDeleteTarget(null);
    },
    onError: () => toast.error("Failed to delete hospital"),
  });

  // ── Helpers ─────────────────────────────────────────────────────────────────
  const openCreate = () => { reset({}); setSelected(null); setMode("create"); };
  const openEdit   = (h: HospitalDto) => {
    setSelected(h);
    reset({
      name: h.name, address: h.address, city: h.city,
      regionId: h.regionId, contactEmail: h.contactEmail,
      contactPhone: h.contactPhone, latitude: h.latitude, longitude: h.longitude,
    });
    setMode("edit");
  };
  const openView   = (h: HospitalDto) => { setSelected(h); setMode("view"); };
  const closeModal = () => { setMode(null); setSelected(null); reset({}); };

  const onSubmit = (data: FormData) => {
    if (mode === "create") createMutation.mutate(data);
    else if (mode === "edit" && selected) updateMutation.mutate({ id: selected.id, body: data });
  };

  // ── Table columns ────────────────────────────────────────────────────────────
  const columns = [
    { key: "name",       header: "Hospital",   render: (r: HospitalDto) => <span className="font-medium text-gray-900">{r.name}</span> },
    { key: "city",       header: "City" },
    { key: "regionName", header: "Region" },
    { key: "contactEmail", header: "Email",  render: (r: HospitalDto) => <span className="text-gray-500 text-xs">{r.contactEmail}</span> },
    { key: "contactPhone", header: "Phone",  render: (r: HospitalDto) => <span className="text-gray-500 text-xs">{r.contactPhone}</span> },
    { key: "isActive",    header: "Status",     render: (r: HospitalDto) => (
      <Badge variant={r.isActive ? "success" : "gray"}>{r.isActive ? "Active" : "Inactive"}</Badge>
    )},
    { key: "actions",     header: "Actions",    render: (r: HospitalDto) => (
      <ActionMenu
        onView={() => openView(r)}
        onEdit={() => openEdit(r)}
        onDelete={() => setDeleteTarget(r)}
      />
    )},
  ];

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="page-header">
        <div>
          <h2 className="page-title">Hospitals</h2>
          <p className="text-sm text-gray-500 mt-0.5">
            {data?.totalCount ?? 0} registered hospitals
          </p>
        </div>
        <button className="btn-primary" onClick={openCreate}>
          <Plus className="h-4 w-4" /> Add Hospital
        </button>
      </div>

      {/* Search */}
      <div className="relative max-w-sm">
        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-gray-400" />
        <input
          value={search}
          onChange={(e) => { setSearch(e.target.value); setPage(1); }}
          placeholder="Search hospitals…"
          className="input pl-9"
        />
      </div>

      {/* Table */}
      {isLoading ? <PageSpinner /> : (
        <>
          <Table columns={columns} data={data?.items ?? []} keyField="id" emptyMessage="No hospitals found" />
          <Pagination page={page} totalPages={data?.totalPages ?? 1} onPageChange={setPage} />
        </>
      )}

      {/* Create / Edit Modal */}
      <Modal
        open={mode === "create" || mode === "edit"}
        onClose={closeModal}
        title={mode === "create" ? "Add Hospital" : "Edit Hospital"}
        size="lg"
      >
        <form onSubmit={handleSubmit(onSubmit)} className="grid grid-cols-2 gap-4">
          <FormField label="Hospital Name" error={errors.name?.message} required className="col-span-2">
            <input {...register("name")} className="input" placeholder="e.g. City General Hospital" />
          </FormField>
          <FormField label="Address" error={errors.address?.message} required className="col-span-2">
            <input {...register("address")} className="input" placeholder="Street address" />
          </FormField>
          <FormField label="City" error={errors.city?.message} required>
            <input {...register("city")} className="input" placeholder="City name" />
          </FormField>
          <FormField label="Region" error={errors.regionId?.message} required>
            <select {...register("regionId")} className="input">
              <option value="">Select region…</option>
              {(regions ?? []).map(r => (
                <option key={r.id} value={r.id}>{r.name}</option>
              ))}
            </select>
          </FormField>
          <FormField label="Contact Email" error={errors.contactEmail?.message} required>
            <input {...register("contactEmail")} type="email" className="input" placeholder="contact@hospital.com" />
          </FormField>
          <FormField label="Contact Phone" error={errors.contactPhone?.message} required>
            <input {...register("contactPhone")} className="input" placeholder="+1-555-0000" />
          </FormField>
          <FormField label="Latitude" error={errors.latitude?.message} required>
            <input {...register("latitude")} type="number" step="any" className="input" placeholder="e.g. 40.7128" />
          </FormField>
          <FormField label="Longitude" error={errors.longitude?.message} required>
            <input {...register("longitude")} type="number" step="any" className="input" placeholder="e.g. -74.0060" />
          </FormField>

          <div className="col-span-2 flex justify-end gap-3 pt-2 border-t">
            <button type="button" onClick={closeModal} className="btn-secondary">Cancel</button>
            <button type="submit" disabled={isSubmitting || createMutation.isPending || updateMutation.isPending} className="btn-primary">
              {isSubmitting ? "Saving…" : mode === "create" ? "Create Hospital" : "Save Changes"}
            </button>
          </div>
        </form>
      </Modal>

      {/* View Modal */}
      <Modal open={mode === "view"} onClose={closeModal} title="Hospital Details" size="md">
        {selected && (
          <dl className="space-y-3">
            {[
              ["Hospital Name",  selected.name],
              ["Address",        selected.address],
              ["City",           selected.city],
              ["Region",         selected.regionName],
              ["Contact Email",  selected.contactEmail],
              ["Contact Phone",  selected.contactPhone],
              ["Coordinates",    `${selected.latitude}, ${selected.longitude}`],
              ["Status",         selected.isActive ? "Active" : "Inactive"],
            ].map(([k, v]) => (
              <div key={k} className="flex justify-between border-b pb-2 last:border-0 text-sm">
                <dt className="text-gray-500 font-medium">{k}</dt>
                <dd className="text-gray-900 font-semibold text-right">{v}</dd>
              </div>
            ))}
          </dl>
        )}
      </Modal>

      {/* Delete Confirm */}
      <ConfirmDelete
        open={!!deleteTarget}
        onClose={() => setDeleteTarget(null)}
        onConfirm={() => deleteTarget && deleteMutation.mutate(deleteTarget.id)}
        isDeleting={deleteMutation.isPending}
        title="Delete Hospital"
        message={`Are you sure you want to delete "${deleteTarget?.name}"? This action cannot be undone.`}
      />
    </div>
  );
}
