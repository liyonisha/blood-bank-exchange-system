"use client";

import { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { Search, Droplets, MapPin } from "lucide-react";
import api from "@/lib/axios";
import { PublicBloodAvailabilityDto } from "@/types";
import { BLOOD_TYPE_LABELS, formatDateTime } from "@/lib/utils";
import Link from "next/link";

const BLOOD_TYPES = ["APositive","ANegative","BPositive","BNegative","ABPositive","ABNegative","OPositive","ONegative"];

export default function PublicMapPage() {
  const [bloodType, setBloodType] = useState("");
  const [city, setCity]           = useState("");

  const { data, isLoading } = useQuery<PublicBloodAvailabilityDto[]>({
    queryKey: ["public", "availability", bloodType, city],
    queryFn: async () => {
      const res = await api.get<PublicBloodAvailabilityDto[]>("/public/blood-availability", {
        params: {
          ...(bloodType ? { bloodType } : {}),
          ...(city      ? { city }      : {}),
        },
      });
      return res.data;
    },
  });

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="bg-white border-b">
        <div className="mx-auto max-w-6xl px-4 py-4 flex items-center justify-between">
          <div className="flex items-center gap-2">
            <Droplets className="h-7 w-7 text-blood-600" />
            <span className="text-xl font-bold text-gray-900">BloodBank</span>
          </div>
          <Link href="/login" className="btn-primary text-xs px-3 py-2">Sign In</Link>
        </div>
      </header>

      {/* Hero */}
      <div className="bg-gradient-to-br from-blood-700 to-blood-950 text-white py-12 px-4">
        <div className="mx-auto max-w-2xl text-center">
          <h1 className="text-3xl font-bold mb-3">Blood Availability Search</h1>
          <p className="text-blood-100">Check real-time blood stock at hospitals near you</p>
          <div className="mt-6 flex flex-col sm:flex-row gap-3 justify-center">
            <select
              value={bloodType}
              onChange={(e) => setBloodType(e.target.value)}
              className="rounded-lg border-0 px-4 py-2.5 text-gray-900 text-sm w-full sm:w-auto"
            >
              <option value="">All Blood Types</option>
              {BLOOD_TYPES.map(t => (
                <option key={t} value={t}>{BLOOD_TYPE_LABELS[t]}</option>
              ))}
            </select>
            <div className="relative flex-1 max-w-sm">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-gray-400" />
              <input
                value={city}
                onChange={(e) => setCity(e.target.value)}
                placeholder="Filter by city…"
                className="w-full rounded-lg border-0 pl-9 pr-4 py-2.5 text-gray-900 text-sm"
              />
            </div>
          </div>
        </div>
      </div>

      {/* Results */}
      <div className="mx-auto max-w-6xl px-4 py-8">
        {isLoading ? (
          <div className="flex justify-center py-16">
            <div className="h-8 w-8 animate-spin rounded-full border-4 border-blood-600 border-t-transparent" />
          </div>
        ) : (
          <>
            <p className="text-sm text-gray-500 mb-4">
              {(data ?? []).length} result{(data ?? []).length !== 1 ? "s" : ""} found
            </p>
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
              {(data ?? []).map((item, i) => (
                <div key={i} className="card p-5 space-y-3">
                  <div className="flex items-start justify-between">
                    <div>
                      <p className="font-semibold text-gray-900 text-sm">{item.hospitalName}</p>
                      <div className="flex items-center gap-1 mt-0.5">
                        <MapPin className="h-3 w-3 text-gray-400" />
                        <span className="text-xs text-gray-500">{item.city}</span>
                      </div>
                    </div>
                    <span className="text-2xl font-black text-blood-700">
                      {BLOOD_TYPE_LABELS[item.bloodType] ?? item.bloodType}
                    </span>
                  </div>
                  <div className="flex items-center justify-between">
                    <span className="text-sm text-gray-600">Available Units</span>
                    <span className={`text-lg font-bold ${item.availableUnits < 10 ? "text-red-600" : "text-green-600"}`}>
                      {item.availableUnits}
                    </span>
                  </div>
                  <div className={`h-1.5 rounded-full ${item.availableUnits < 5 ? "bg-red-200" : "bg-gray-200"}`}>
                    <div
                      className={`h-1.5 rounded-full ${item.availableUnits < 5 ? "bg-red-500" : item.availableUnits < 20 ? "bg-yellow-500" : "bg-green-500"}`}
                      style={{ width: `${Math.min(100, (item.availableUnits / 50) * 100)}%` }}
                    />
                  </div>
                  <p className="text-xs text-gray-400">Updated {formatDateTime(item.lastUpdated)}</p>
                </div>
              ))}
              {(data ?? []).length === 0 && (
                <div className="col-span-3 py-16 text-center text-gray-400">
                  <Droplets className="h-10 w-10 mx-auto mb-3 opacity-20" />
                  <p>No blood availability data found for your search</p>
                </div>
              )}
            </div>
          </>
        )}
      </div>
    </div>
  );
}
