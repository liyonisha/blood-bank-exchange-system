"use client";

import { useQuery } from "@tanstack/react-query";
import { Droplets, Award, Calendar, Heart, Shield } from "lucide-react";
import api from "@/lib/axios";
import { PageSpinner } from "@/components/ui/Spinner";
import { DonorDto } from "@/types";
import { BLOOD_TYPE_LABELS, formatDate } from "@/lib/utils";

interface DonationRecord {
  id: string;
  date: string;
  hospitalName: string;
  componentType: string;
  units: number;
  notes?: string;
}

const BADGE_META: Record<string, { next: string; color: string }> = {
  NewDonor:  { next: "Bronze (1 donation)",    color: "text-gray-500" },
  Bronze:    { next: "Silver (5 donations)",    color: "text-orange-600" },
  Silver:    { next: "Gold (10 donations)",     color: "text-blue-600" },
  Gold:      { next: "Platinum (20 donations)", color: "text-yellow-600" },
  Platinum:  { next: "Legend (50 donations)",   color: "text-purple-600" },
  Legend:    { next: "Maximum tier reached!",   color: "text-red-600" },
};

export default function DonorHealthPage() {
  const { data: profile, isLoading: loadingProfile } = useQuery<DonorDto>({
    queryKey: ["donor", "profile"],
    queryFn: async () => (await api.get<DonorDto>("/donors/my-profile")).data,
  });

  const { data: history, isLoading: loadingHistory } = useQuery<DonationRecord[]>({
    queryKey: ["donor", "history"],
    queryFn: async () => (await api.get<DonationRecord[]>("/donors/my-donation-history")).data,
  });

  if (loadingProfile || loadingHistory) return <PageSpinner />;
  if (!profile) return null;

  const meta = BADGE_META[profile.badge] ?? BADGE_META.NewDonor;

  return (
    <div className="space-y-6">
      <div className="page-header">
        <h2 className="page-title">Health Passport</h2>
      </div>

      {/* Health ID card */}
      <div className="rounded-2xl overflow-hidden shadow-lg max-w-sm">
        <div className="bg-gradient-to-r from-blood-800 to-blood-600 p-6 text-white">
          <div className="flex items-center justify-between mb-4">
            <div className="flex items-center gap-2">
              <Droplets className="h-5 w-5" />
              <span className="font-bold text-sm tracking-wide uppercase">Health Passport</span>
            </div>
            <Shield className="h-5 w-5 text-blood-200" />
          </div>
          <p className="text-lg font-bold">{profile.fullName}</p>
          <p className="text-blood-200 text-sm">{profile.email}</p>
          <div className="mt-4 flex items-end justify-between">
            <div>
              <p className="text-blood-200 text-xs">Blood Type</p>
              <p className="text-3xl font-black">{BLOOD_TYPE_LABELS[profile.bloodType] ?? profile.bloodType}</p>
            </div>
            <div className="text-right">
              <p className="text-blood-200 text-xs">Badge</p>
              <p className="text-xl font-bold">{profile.badge}</p>
            </div>
          </div>
        </div>
        <div className="bg-gray-900 px-6 py-3 flex justify-between text-xs text-gray-400">
          <span>Donations: <span className="text-white font-bold">{profile.totalDonations}</span></span>
          <span>Age: <span className="text-white font-bold">{profile.age}</span></span>
        </div>
      </div>

      {/* Badge progress */}
      <div className="card p-5 max-w-sm">
        <h3 className="font-semibold text-gray-900 mb-3 flex items-center gap-2">
          <Award className="h-4 w-4 text-yellow-500" /> Badge Progress
        </h3>
        <p className={`text-sm font-medium ${meta.color}`}>{meta.next}</p>
        <div className="mt-3 space-y-1.5 text-sm text-gray-600">
          {[
            ["Total Donations",     profile.totalDonations],
            ["Last Donation",       formatDate(profile.lastDonationDate)],
            ["Next Eligible",       formatDate(profile.nextEligibleDate)],
            ["Currently Available", profile.isAvailable ? "Yes" : "No"],
          ].map(([k, v]) => (
            <div key={String(k)} className="flex justify-between border-b pb-1 last:border-0">
              <span className="text-gray-400">{k}</span>
              <span className="font-medium">{v}</span>
            </div>
          ))}
        </div>
        {profile.medicalConditions && (
          <div className="mt-3 rounded-lg bg-yellow-50 border border-yellow-100 p-3 text-xs text-yellow-800">
            <strong>Medical notes:</strong> {profile.medicalConditions}
          </div>
        )}
      </div>

      {/* Donation history */}
      <div className="card overflow-hidden">
        <div className="px-5 py-4 border-b">
          <h3 className="font-semibold text-gray-900 flex items-center gap-2">
            <Heart className="h-4 w-4 text-blood-600" /> Donation History
          </h3>
        </div>
        <div className="overflow-x-auto">
          <table className="min-w-full divide-y divide-gray-100 text-sm">
            <thead className="bg-gray-50">
              <tr>
                {["Date","Hospital","Component","Units","Notes"].map(h => (
                  <th key={h} className="px-4 py-3 text-left font-semibold text-gray-600">{h}</th>
                ))}
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {(history ?? []).map((d) => (
                <tr key={d.id} className="hover:bg-gray-50">
                  <td className="px-4 py-3 text-gray-600">{formatDate(d.date)}</td>
                  <td className="px-4 py-3 font-medium">{d.hospitalName}</td>
                  <td className="px-4 py-3">{d.componentType}</td>
                  <td className="px-4 py-3">{d.units}</td>
                  <td className="px-4 py-3 text-gray-400">{d.notes ?? "—"}</td>
                </tr>
              ))}
              {(history ?? []).length === 0 && (
                <tr><td colSpan={5} className="py-8 text-center text-gray-400">No donation history</td></tr>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
