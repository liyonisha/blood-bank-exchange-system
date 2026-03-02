"use client";

import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { useEffect } from "react";
import toast from "react-hot-toast";
import api from "@/lib/axios";
import { PageSpinner } from "@/components/ui/Spinner";
import { DonorDto } from "@/types";

const BLOOD_TYPE_LABELS: Record<string, string> = {
  APositive: "A+", ANegative: "A−", BPositive: "B+", BNegative: "B−",
  ABPositive: "AB+", ABNegative: "AB−", OPositive: "O+", ONegative: "O−",
};

interface ProfileForm {
  fullName: string;
  phone: string;
  weight: number;
  latitude: number;
  longitude: number;
  preferredChannel: string;
  optedOutOfAlerts: boolean;
}

export default function DonorProfilePage() {
  const qc = useQueryClient();

  const { data: profile, isLoading } = useQuery<DonorDto>({
    queryKey: ["donor", "profile"],
    queryFn: async () => {
      const res = await api.get<DonorDto>("/donors/profile");
      return res.data;
    },
  });

  const { register, handleSubmit, reset, formState: { isSubmitting, isDirty } } = useForm<ProfileForm>();

  useEffect(() => {
    if (profile) {
      reset({
        fullName:          profile.fullName,
        phone:             (profile as { phone?: string }).phone ?? "",
        weight:            (profile as { weight?: number }).weight ?? 60,
        latitude:          (profile as { latitude?: number }).latitude ?? 0,
        longitude:         (profile as { longitude?: number }).longitude ?? 0,
        preferredChannel:  (profile as { preferredNotificationChannel?: string }).preferredNotificationChannel ?? "Email",
        optedOutOfAlerts:  (profile as { optedOutOfAlerts?: boolean }).optedOutOfAlerts ?? false,
      });
    }
  }, [profile, reset]);

  const mutation = useMutation({
    mutationFn: (body: ProfileForm) =>
      api.put("/donors/profile", {
        fullName:          body.fullName,
        weight:            body.weight,
        phone:             body.phone,
        latitude:          body.latitude,
        longitude:         body.longitude,
        preferredChannel:  body.preferredChannel,
        optedOutOfAlerts:  body.optedOutOfAlerts,
      }),
    onSuccess: () => {
      toast.success("Profile updated successfully!");
      qc.invalidateQueries({ queryKey: ["donor", "profile"] });
    },
    onError: () => toast.error("Failed to update profile"),
  });

  if (isLoading) return <PageSpinner />;
  if (!profile) return null;

  const bloodLabel = BLOOD_TYPE_LABELS[profile.bloodType as string] ?? profile.bloodType;
  const badge      = (profile as { badge?: string }).badge ?? "None";
  const totalDons  = (profile as { totalDonations?: number }).totalDonations ?? 0;

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-xl font-bold text-gray-900">My Profile</h2>
        <p className="text-sm text-gray-500">Update your donor information</p>
      </div>

      <div className="bg-white rounded-xl border border-gray-100 shadow-sm p-6 max-w-lg">
        {/* Read-only header */}
        <div className="mb-6 flex items-center gap-4">
          <div className="h-16 w-16 rounded-full bg-blood-600 flex items-center justify-center text-white text-2xl font-bold shrink-0">
            {profile.fullName?.[0]?.toUpperCase() ?? "?"}
          </div>
          <div>
            <p className="font-bold text-gray-900 text-lg uppercase">{profile.fullName}</p>
            <div className="mt-1 flex items-center gap-2 flex-wrap">
              <span className="font-bold text-blood-700">{bloodLabel}</span>
              <span className="text-gray-300">|</span>
              <span className="text-sm text-gray-500">{badge}</span>
              <span className="text-gray-300">|</span>
              <span className="text-sm text-gray-500">{totalDons} donations</span>
            </div>
          </div>
        </div>

        <form onSubmit={handleSubmit((d) => mutation.mutate(d))} className="space-y-4">

          {/* Full Name */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Full Name</label>
            <input {...register("fullName")} className="input" placeholder="Your full name" />
          </div>

          {/* Phone */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Phone</label>
            <input {...register("phone")} className="input" placeholder="+94761234567" />
          </div>

          {/* Weight */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Weight (kg)</label>
            <input {...register("weight", { valueAsNumber: true })} type="number" min={50} className="input" placeholder="60" />
          </div>

          {/* Notification Channel */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Preferred Notification</label>
            <select {...register("preferredChannel")} className="input">
              <option value="Email">Email</option>
              <option value="SMS">SMS</option>
              <option value="Push">Push</option>
            </select>
          </div>

          {/* Opted Out */}
          <div className="flex items-center gap-3 pt-1">
            <input
              {...register("optedOutOfAlerts")}
              type="checkbox"
              id="optOut"
              className="h-4 w-4 rounded text-blood-600 focus:ring-blood-500"
            />
            <label htmlFor="optOut" className="text-sm font-medium text-gray-700">
              Opt out of blood request alerts
            </label>
          </div>

          <div className="pt-2">
            <button
              type="submit"
              disabled={isSubmitting || !isDirty}
              className="btn-primary disabled:opacity-50"
            >
              {isSubmitting ? (
                <span className="flex items-center gap-2">
                  <span className="h-4 w-4 animate-spin rounded-full border-2 border-white border-t-transparent" />
                  Saving…
                </span>
              ) : "Save Changes"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
