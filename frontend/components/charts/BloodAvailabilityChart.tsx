"use client";

import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid,
  Tooltip, ResponsiveContainer, Cell, Legend,
} from "recharts";
import { BloodAvailabilityItem } from "@/types";
import { BLOOD_TYPE_LABELS } from "@/lib/utils";

interface Props {
  data: BloodAvailabilityItem[];
  title?: string;
}

const COLORS = ["#c80d0d", "#ff6464", "#ff2d2d", "#a50f0f", "#ff9d9d", "#ed1515", "#4b0404", "#881414"];

export default function BloodAvailabilityChart({ data, title = "Blood Availability" }: Props) {
  const formatted = data.map((d) => ({
    ...d,
    name: BLOOD_TYPE_LABELS[d.bloodType] ?? d.bloodType,
  }));

  return (
    <div className="card p-5">
      <h3 className="text-sm font-semibold text-gray-700 mb-4">{title}</h3>
      <ResponsiveContainer width="100%" height={240}>
        <BarChart data={formatted} margin={{ top: 4, right: 16, bottom: 0, left: 0 }}>
          <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
          <XAxis dataKey="name" tick={{ fontSize: 12 }} />
          <YAxis tick={{ fontSize: 11 }} />
          <Tooltip
            contentStyle={{ fontSize: 12, borderRadius: 8 }}
            formatter={(val: number) => [`${val} units`, "Available"]}
          />
          <Legend wrapperStyle={{ fontSize: 12 }} />
          <Bar dataKey="availableUnits" name="Available" radius={[4, 4, 0, 0]}>
            {formatted.map((_, i) => (
              <Cell key={i} fill={COLORS[i % COLORS.length]} />
            ))}
          </Bar>
        </BarChart>
      </ResponsiveContainer>
    </div>
  );
}
