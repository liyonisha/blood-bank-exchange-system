"use client";

import { useState } from "react";
import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { Plus, X, Calendar, MapPin, Users } from "lucide-react";
import toast from "react-hot-toast";
import api from "@/lib/axios";
import { PageSpinner } from "@/components/ui/Spinner";
import { formatDate } from "@/lib/utils";

interface CampDto {
  id: string;
  name: string;
  location: string;
  city: string;
  startDate: string;
  endDate: string;
  maxDonors: number;
  registeredDonors: number;
  isActive: boolean;
}

interface CampForm {
  name: string;
  location: string;
  city: string;
  startDate: string;
  endDate: string;
  maxDonors: number;
}

export default function HospitalCampsPage() {
  const qc = useQueryClient();
  const [modal, setModal] = useState(false);

  const { data: camps, isLoading } = useQuery<CampDto[]>({
    queryKey: ["hospital", "camps"],
    queryFn: async () => {
      const res = await api.get<CampDto[]>("/camps/my-hospital");
      return res.data;
    },
  });

  const { register, handleSubmit, reset, formState: { isSubmitting } } = useForm<CampForm>();

  const mutation = useMutation({
    mutationFn: (body: CampForm) => api.post("/camps", body),
    onSuccess: () => {
      toast.success("Camp created");
      qc.invalidateQueries({ queryKey: ["hospital", "camps"] });
      setModal(false);
      reset();
    },
    onError: () => toast.error("Failed to create camp"),
  });

  return (
    <div className="space-y-5">
      <div className="page-header">
        <div>
          <h2 className="page-title">Donation Camps</h2>
          <p className="text-sm text-gray-500">Schedule and manage blood donation events</p>
        </div>
        <button className="btn-primary" onClick={() => setModal(true)}>
          <Plus className="h-4 w-4" /> New Camp
        </button>
      </div>

      {isLoading ? <PageSpinner /> : (
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {(camps ?? []).map((camp) => (
            <div key={camp.id} className="card p-5 space-y-3">
              <div className="flex items-start justify-between">
                <h3 className="font-semibold text-gray-900">{camp.name}</h3>
                <span className={`badge ${camp.isActive ? "bg-green-100 text-green-800" : "bg-gray-100 text-gray-600"}`}>
                  {camp.isActive ? "Active" : "Ended"}
                </span>
              </div>
              <div className="space-y-1.5 text-sm text-gray-600">
                <div className="flex items-center gap-2">
                  <MapPin className="h-4 w-4 text-gray-400" />
                  {camp.location}, {camp.city}
                </div>
                <div className="flex items-center gap-2">
                  <Calendar className="h-4 w-4 text-gray-400" />
                  {formatDate(camp.startDate)} – {formatDate(camp.endDate)}
                </div>
                <div className="flex items-center gap-2">
                  <Users className="h-4 w-4 text-gray-400" />
                  {camp.registeredDonors} / {camp.maxDonors} donors
                </div>
              </div>
              <div className="w-full bg-gray-200 rounded-full h-1.5">
                <div
                  className="bg-blood-600 h-1.5 rounded-full"
                  style={{ width: `${Math.min(100, (camp.registeredDonors / camp.maxDonors) * 100)}%` }}
                />
              </div>
            </div>
          ))}
          {(camps ?? []).length === 0 && (
            <div className="col-span-3 py-16 text-center text-gray-400">No camps scheduled</div>
          )}
        </div>
      )}

      {modal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4">
          <div className="w-full max-w-md rounded-2xl bg-white shadow-xl">
            <div className="flex items-center justify-between border-b px-6 py-4">
              <h3 className="font-semibold text-gray-900">Schedule Donation Camp</h3>
              <button onClick={() => setModal(false)} className="text-gray-400 hover:text-gray-600"><X className="h-5 w-5" /></button>
            </div>
            <form onSubmit={handleSubmit((d) => mutation.mutate(d))} className="px-6 py-4 space-y-4">
              <div>
                <label className="label">Camp Name</label>
                <input {...register("name", { required: true })} className="input" placeholder="e.g. World Blood Donor Day Drive" />
              </div>
              <div>
                <label className="label">Location / Venue</label>
                <input {...register("location", { required: true })} className="input" />
              </div>
              <div>
                <label className="label">City</label>
                <input {...register("city", { required: true })} className="input" />
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="label">Start Date</label>
                  <input {...register("startDate", { required: true })} type="date" className="input" />
                </div>
                <div>
                  <label className="label">End Date</label>
                  <input {...register("endDate", { required: true })} type="date" className="input" />
                </div>
              </div>
              <div>
                <label className="label">Max Donors</label>
                <input {...register("maxDonors", { valueAsNumber: true })} type="number" min={1} defaultValue={100} className="input" />
              </div>
              <div className="flex justify-end gap-3 pt-2">
                <button type="button" onClick={() => setModal(false)} className="btn-secondary">Cancel</button>
                <button type="submit" disabled={isSubmitting} className="btn-primary">Create Camp</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
