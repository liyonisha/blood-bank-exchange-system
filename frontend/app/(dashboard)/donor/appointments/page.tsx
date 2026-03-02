"use client";

import { useState, useRef, useEffect } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { Calendar, Plus, Trash2, CheckCircle, XCircle, AlertCircle, Clock, Eye, MoreVertical, Pencil } from "lucide-react";
import { useForm } from "react-hook-form";
import toast from "react-hot-toast";
import api from "@/lib/axios";
import { PageSpinner } from "@/components/ui/Spinner";
import Modal from "@/components/ui/Modal";
import ConfirmDelete from "@/components/ui/ConfirmDelete";

interface AppointmentDto {
  id: string;
  hospitalId: string;
  hospitalName: string;
  scheduledAt: string;
  status: string;
  hemoglobinLevel?: number;
  bloodPressure?: string;
  unitsCollected?: number;
  notes?: string;
}

interface HospitalOption {
  id: string;
  name: string;
  city: string;
}

interface BookForm {
  hospitalId: string;
  scheduledAt: string;
}

function formatDateTime(d?: string | null) {
  if (!d) return "—";
  // Strip trailing Z so the string is parsed as local time (not UTC-shifted)
  const local = d.endsWith("Z") ? d.slice(0, -1) : d;
  return new Date(local).toLocaleString("en-US", {
    year: "numeric", month: "short", day: "numeric",
    hour: "2-digit", minute: "2-digit",
  });
}

function StatusBadge({ status }: { status: string }) {
  const map: Record<string, { color: string; icon: React.ReactNode }> = {
    Booked:    { color: "bg-blue-100 text-blue-700",   icon: <Clock className="h-3 w-3" /> },
    Completed: { color: "bg-green-100 text-green-700", icon: <CheckCircle className="h-3 w-3" /> },
    Cancelled: { color: "bg-red-100 text-red-700",     icon: <XCircle className="h-3 w-3" /> },
    NoShow:    { color: "bg-gray-100 text-gray-600",   icon: <AlertCircle className="h-3 w-3" /> },
  };
  const s = map[status] ?? { color: "bg-gray-100 text-gray-600", icon: null };
  return (
    <span className={`inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium ${s.color}`}>
      {s.icon} {status}
    </span>
  );
}

function ActionMenu({
  appt,
  onView,
  onEdit,
  onCancel,
}: {
  appt: AppointmentDto;
  onView: () => void;
  onEdit?: () => void;
  onCancel?: () => void;
}) {
  const [open, setOpen] = useState(false);
  const ref = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const handler = (e: MouseEvent) => {
      if (ref.current && !ref.current.contains(e.target as Node)) setOpen(false);
    };
    document.addEventListener("mousedown", handler);
    return () => document.removeEventListener("mousedown", handler);
  }, []);

  return (
    <div ref={ref} className="relative inline-block">
      <button
        onClick={() => setOpen(p => !p)}
        className="p-1.5 rounded-lg hover:bg-gray-100 text-gray-500 hover:text-gray-700 transition"
      >
        <MoreVertical className="h-4 w-4" />
      </button>

      {open && (
        <div className="absolute right-0 z-20 mt-1 w-48 rounded-xl border border-gray-100 bg-white shadow-lg py-1">
          <button
            onClick={() => { onView(); setOpen(false); }}
            className="flex w-full items-center gap-2.5 px-4 py-2 text-sm text-gray-700 hover:bg-gray-50 transition"
          >
            <Eye className="h-4 w-4 text-gray-400" /> View Details
          </button>
          {onEdit && (
            <button
              onClick={() => { onEdit(); setOpen(false); }}
              className="flex w-full items-center gap-2.5 px-4 py-2 text-sm text-gray-700 hover:bg-gray-50 transition"
            >
              <Pencil className="h-4 w-4 text-gray-400" /> Edit Appointment
            </button>
          )}
          {onCancel && (
            <>
              <div className="my-1 border-t border-gray-100" />
              <button
                onClick={() => { onCancel(); setOpen(false); }}
                className="flex w-full items-center gap-2.5 px-4 py-2 text-sm text-red-600 hover:bg-red-50 transition"
              >
                <Trash2 className="h-4 w-4" /> Cancel Appointment
              </button>
            </>
          )}
        </div>
      )}
    </div>
  );
}

export default function DonorAppointmentsPage() {
  const qc = useQueryClient();
  const [showBook, setShowBook]       = useState(false);
  const [cancelId, setCancelId]       = useState<string | null>(null);
  const [viewAppt, setViewAppt]       = useState<AppointmentDto | null>(null);
  const [editAppt, setEditAppt]       = useState<AppointmentDto | null>(null);

  // Fetch appointments
  const { data: appointments, isLoading } = useQuery<AppointmentDto[]>({
    queryKey: ["donor", "appointments"],
    queryFn: async () => {
      const res = await api.get("/donors/appointments");
      return res.data?.items ?? res.data ?? [];
    },
  });

  // Fetch hospitals for the booking form — always fetch so dropdown is ready
  const { data: hospitals } = useQuery<HospitalOption[]>({
    queryKey: ["hospitals", "list"],
    queryFn: async () => {
      const res = await api.get("/hospitals", { params: { pageSize: 100 } });
      return res.data?.items ?? res.data ?? [];
    },
  });

  const { register, handleSubmit, reset, formState: { isSubmitting, errors } } = useForm<BookForm>();
  const { register: regEdit, handleSubmit: handleEdit, reset: resetEdit, formState: { isSubmitting: isEditSubmitting, errors: editErrors } } = useForm<BookForm>();

  // Book appointment
  const bookMutation = useMutation({
    mutationFn: (body: BookForm) =>
      api.post("/donors/appointments", {
        hospitalId:  body.hospitalId,
        scheduledAt: body.scheduledAt.length === 16
          ? body.scheduledAt + ":00"
          : body.scheduledAt,
      }),
    onSuccess: () => {
      toast.success("Appointment booked! Confirmation email sent.");
      qc.invalidateQueries({ queryKey: ["donor", "appointments"] });
      setShowBook(false);
      reset();
    },
    onError: (err: unknown) => {
      const msg = (err as { response?: { data?: { errors?: Record<string, string[]> } } })
        ?.response?.data?.errors;
      const first = msg ? Object.values(msg).flat()[0] : null;
      toast.error(first ?? "Failed to book appointment");
    },
  });

  // Edit / reschedule appointment
  const editMutation = useMutation({
    mutationFn: (body: BookForm & { id: string }) =>
      api.put(`/donors/appointments/${body.id}`, {
        hospitalId:  body.hospitalId,
        scheduledAt: body.scheduledAt.length === 16
          ? body.scheduledAt + ":00"
          : body.scheduledAt,
      }),
    onSuccess: () => {
      toast.success("Appointment updated!");
      qc.invalidateQueries({ queryKey: ["donor", "appointments"] });
      setEditAppt(null);
      resetEdit();
    },
    onError: (err: unknown) => {
      const msg = (err as { response?: { data?: { errors?: Record<string, string[]> } } })
        ?.response?.data?.errors;
      const first = msg ? Object.values(msg).flat()[0] : null;
      toast.error(first ?? "Failed to update appointment");
    },
  });

  // Cancel appointment
  const cancelMutation = useMutation({
    mutationFn: (id: string) => api.delete(`/donors/appointments/${id}`),
    onSuccess: () => {
      toast.success("Appointment cancelled");
      qc.invalidateQueries({ queryKey: ["donor", "appointments"] });
      setCancelId(null);
    },
    onError: () => toast.error("Failed to cancel appointment"),
  });

  // Min datetime = now + 1 hour (in local time for the datetime-local input)
  const minDateTime = (() => {
    const d = new Date(Date.now() + 60 * 60 * 1000);
    const pad = (n: number) => String(n).padStart(2, "0");
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
  })();

  const all      = appointments ?? [];
  const upcoming = all.filter(a => a.status === "Booked");
  const past     = all.filter(a => a.status !== "Booked");

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-xl font-bold text-gray-900">Appointments</h2>
          <p className="text-sm text-gray-500">Your scheduled donation appointments</p>
        </div>
        <button onClick={() => setShowBook(true)} className="btn-primary flex items-center gap-2">
          <Plus className="h-4 w-4" /> Book Appointment
        </button>
      </div>

      {isLoading ? <PageSpinner /> : (
        <div className="space-y-6">

          {/* ── Upcoming table ── */}
          <div className="bg-white rounded-xl border border-gray-100 shadow-sm overflow-hidden">
            <div className="flex items-center justify-between px-5 py-4 border-b border-gray-100">
              <h3 className="text-sm font-semibold text-gray-700">
                Upcoming
                <span className="ml-2 inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-700">
                  {upcoming.length}
                </span>
              </h3>
            </div>

            {upcoming.length === 0 ? (
              <div className="py-14 text-center">
                <Calendar className="h-9 w-9 text-gray-200 mx-auto mb-2" />
                <p className="text-sm text-gray-400">No upcoming appointments</p>
                <button onClick={() => setShowBook(true)} className="mt-2 text-sm text-blood-600 font-medium hover:underline">
                  Book one now
                </button>
              </div>
            ) : (
              <div className="overflow-x-auto">
                <table className="w-full text-sm">
                  <thead>
                    <tr className="bg-gray-50 text-left text-xs font-semibold text-gray-500 uppercase tracking-wide">
                      <th className="px-5 py-3">Hospital</th>
                      <th className="px-5 py-3">Date & Time</th>
                      <th className="px-5 py-3">Status</th>
                      <th className="px-5 py-3 text-right">Actions</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-50">
                    {upcoming.map((appt) => (
                      <tr key={appt.id} className="hover:bg-gray-50 transition-colors">
                        <td className="px-5 py-4 font-medium text-gray-900">{appt.hospitalName}</td>
                        <td className="px-5 py-4 text-gray-600">
                          <div className="flex items-center gap-1.5">
                            <Calendar className="h-3.5 w-3.5 text-gray-400 shrink-0" />
                            {formatDateTime(appt.scheduledAt)}
                          </div>
                        </td>
                        <td className="px-5 py-4">
                          <StatusBadge status={appt.status} />
                        </td>
                        <td className="px-5 py-4 text-right">
                          <ActionMenu
                            appt={appt}
                            onView={() => setViewAppt(appt)}
                            onEdit={() => {
                              setEditAppt(appt);
                              const dt = appt.scheduledAt.endsWith("Z")
                                ? appt.scheduledAt.slice(0, -1)
                                : appt.scheduledAt;
                              resetEdit({ hospitalId: appt.hospitalId, scheduledAt: dt.slice(0, 16) });
                            }}
                            onCancel={() => setCancelId(appt.id)}
                          />
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>

          {/* ── Past table ── */}
          {past.length > 0 && (
            <div className="bg-white rounded-xl border border-gray-100 shadow-sm overflow-hidden">
              <div className="px-5 py-4 border-b border-gray-100">
                <h3 className="text-sm font-semibold text-gray-700">
                  History
                  <span className="ml-2 inline-flex items-center px-2 py-0.5 rounded-full text-xs font-medium bg-gray-100 text-gray-600">
                    {past.length}
                  </span>
                </h3>
              </div>
              <div className="overflow-x-auto">
                <table className="w-full text-sm">
                  <thead>
                    <tr className="bg-gray-50 text-left text-xs font-semibold text-gray-500 uppercase tracking-wide">
                      <th className="px-5 py-3">Hospital</th>
                      <th className="px-5 py-3">Date & Time</th>
                      <th className="px-5 py-3">Status</th>
                      <th className="px-5 py-3">Units Collected</th>
                      <th className="px-5 py-3 text-right">Actions</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-50">
                    {past.map((appt) => (
                      <tr key={appt.id} className="hover:bg-gray-50 transition-colors opacity-80">
                        <td className="px-5 py-4 font-medium text-gray-900">{appt.hospitalName}</td>
                        <td className="px-5 py-4 text-gray-600">
                          <div className="flex items-center gap-1.5">
                            <Calendar className="h-3.5 w-3.5 text-gray-400 shrink-0" />
                            {formatDateTime(appt.scheduledAt)}
                          </div>
                        </td>
                        <td className="px-5 py-4">
                          <StatusBadge status={appt.status} />
                        </td>
                        <td className="px-5 py-4 text-gray-600">
                          {appt.unitsCollected
                            ? <span className="text-green-600 font-medium">{appt.unitsCollected} units</span>
                            : <span className="text-gray-400">—</span>}
                        </td>
                        <td className="px-5 py-4 text-right">
                          <ActionMenu
                            appt={appt}
                            onView={() => setViewAppt(appt)}
                          />
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}

          {/* Empty state — no appointments at all */}
          {all.length === 0 && (
            <div className="bg-white rounded-xl border border-gray-100 py-20 text-center">
              <Calendar className="h-10 w-10 text-gray-200 mx-auto mb-3" />
              <p className="text-gray-500 font-medium">No appointments yet</p>
              <button onClick={() => setShowBook(true)} className="mt-2 text-sm text-blood-600 font-medium hover:underline">
                Book your first appointment
              </button>
            </div>
          )}

        </div>
      )}

      {/* ── Book Appointment Modal ── */}
      <Modal open={showBook} onClose={() => { setShowBook(false); reset(); }} title="Book Appointment" size="md">
        <form onSubmit={handleSubmit((d) => bookMutation.mutateAsync(d))} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Hospital <span className="text-red-500">*</span></label>
            <select {...register("hospitalId", { required: "Please select a hospital" })} className="input">
              <option value="">Select a hospital</option>
              {(hospitals ?? []).map(h => (
                <option key={h.id} value={h.id}>{h.name} — {h.city}</option>
              ))}
            </select>
            {errors.hospitalId && (
              <p className="mt-1 text-xs text-red-500">{errors.hospitalId.message}</p>
            )}
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Date & Time <span className="text-red-500">*</span></label>
            <input
              {...register("scheduledAt", { required: "Please select a date and time" })}
              type="datetime-local"
              min={minDateTime}
              className="input"
            />
            {errors.scheduledAt && (
              <p className="mt-1 text-xs text-red-500">{errors.scheduledAt.message}</p>
            )}
          </div>
          <div className="bg-blue-50 border border-blue-100 rounded-lg p-3 text-xs text-blue-700">
            A confirmation email will be sent to you after booking.
          </div>
          <div className="flex gap-3 pt-2">
            <button type="button" onClick={() => { setShowBook(false); reset(); }} className="flex-1 btn-secondary">
              Cancel
            </button>
            <button type="submit" disabled={isSubmitting || bookMutation.isPending} className="flex-1 btn-primary">
              {(isSubmitting || bookMutation.isPending) ? (
                <span className="flex items-center justify-center gap-2">
                  <span className="h-4 w-4 animate-spin rounded-full border-2 border-white border-t-transparent" />
                  Booking…
                </span>
              ) : "Book Appointment"}
            </button>
          </div>
        </form>
      </Modal>

      {/* ── View Details Modal ── */}
      <Modal open={!!viewAppt} onClose={() => setViewAppt(null)} title="Appointment Details" size="md">
        {viewAppt && (
          <div className="space-y-3">
            <div className="flex justify-between items-center">
              <span className="text-sm text-gray-500">Status</span>
              <StatusBadge status={viewAppt.status} />
            </div>
            {[
              { label: "Hospital",    value: viewAppt.hospitalName },
              { label: "Scheduled",   value: formatDateTime(viewAppt.scheduledAt) },
              { label: "Hemoglobin",  value: viewAppt.hemoglobinLevel ? `${viewAppt.hemoglobinLevel} g/dL` : "—" },
              { label: "Blood Press", value: viewAppt.bloodPressure ?? "—" },
              { label: "Units",       value: viewAppt.unitsCollected?.toString() ?? "—" },
              { label: "Notes",       value: viewAppt.notes ?? "—" },
            ].map(({ label, value }) => (
              <div key={label} className="flex justify-between text-sm border-b border-gray-50 pb-2 last:border-0">
                <span className="text-gray-500">{label}</span>
                <span className="font-medium text-gray-900 text-right max-w-[60%]">{value}</span>
              </div>
            ))}
            <button onClick={() => setViewAppt(null)} className="w-full btn-secondary mt-2">Close</button>
          </div>
        )}
      </Modal>

      {/* ── Edit Appointment Modal ── */}
      <Modal open={!!editAppt} onClose={() => { setEditAppt(null); resetEdit(); }} title="Edit Appointment" size="md">
        {editAppt && (
          <form
            onSubmit={handleEdit((d) =>
              editMutation.mutateAsync({ ...d, id: editAppt.id })
            )}
            className="space-y-4"
          >
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Hospital <span className="text-red-500">*</span></label>
              <select {...regEdit("hospitalId", { required: "Please select a hospital" })} className="input">
                <option value="">Select a hospital</option>
                {(hospitals ?? []).map(h => (
                  <option key={h.id} value={h.id}>{h.name} — {h.city}</option>
                ))}
              </select>
              {editErrors.hospitalId && (
                <p className="mt-1 text-xs text-red-500">{editErrors.hospitalId.message}</p>
              )}
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Date & Time <span className="text-red-500">*</span></label>
              <input
                {...regEdit("scheduledAt", { required: "Please select a date and time" })}
                type="datetime-local"
                min={minDateTime}
                className="input"
              />
              {editErrors.scheduledAt && (
                <p className="mt-1 text-xs text-red-500">{editErrors.scheduledAt.message}</p>
              )}
            </div>
            <div className="flex gap-3 pt-2">
              <button type="button" onClick={() => { setEditAppt(null); resetEdit(); }} className="flex-1 btn-secondary">
                Cancel
              </button>
              <button type="submit" disabled={isEditSubmitting || editMutation.isPending} className="flex-1 btn-primary">
                {(isEditSubmitting || editMutation.isPending) ? (
                  <span className="flex items-center justify-center gap-2">
                    <span className="h-4 w-4 animate-spin rounded-full border-2 border-white border-t-transparent" />
                    Saving…
                  </span>
                ) : "Save Changes"}
              </button>
            </div>
          </form>
        )}
      </Modal>

      {/* ── Cancel Confirm ── */}
      <ConfirmDelete
        open={!!cancelId}
        onClose={() => setCancelId(null)}
        onConfirm={() => cancelId && cancelMutation.mutate(cancelId)}
        isDeleting={cancelMutation.isPending}
        title="Cancel Appointment"
        message="Are you sure you want to cancel this appointment? This action cannot be undone."
      />
    </div>
  );
}
