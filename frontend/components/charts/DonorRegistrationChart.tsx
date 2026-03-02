"use client";

import {
  AreaChart, Area, XAxis, YAxis, CartesianGrid,
  Tooltip, ResponsiveContainer,
} from "recharts";
import { TrendItem } from "@/types";
import { format } from "date-fns";

interface Props {
  data: TrendItem[];
  title?: string;
}

export default function DonorRegistrationChart({ data, title = "Donor Registrations" }: Props) {
  const formatted = data.map((d) => ({
    ...d,
    date: format(new Date(d.date), "MMM d"),
  }));

  return (
    <div className="card p-5">
      <h3 className="text-sm font-semibold text-gray-700 mb-4">{title}</h3>
      <ResponsiveContainer width="100%" height={240}>
        <AreaChart data={formatted} margin={{ top: 4, right: 16, bottom: 0, left: 0 }}>
          <defs>
            <linearGradient id="donorGrad" x1="0" y1="0" x2="0" y2="1">
              <stop offset="5%"  stopColor="#c80d0d" stopOpacity={0.15} />
              <stop offset="95%" stopColor="#c80d0d" stopOpacity={0} />
            </linearGradient>
          </defs>
          <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
          <XAxis dataKey="date" tick={{ fontSize: 11 }} />
          <YAxis tick={{ fontSize: 11 }} />
          <Tooltip
            contentStyle={{ fontSize: 12, borderRadius: 8 }}
            formatter={(val: number) => [`${val}`, "New Donors"]}
          />
          <Area
            type="monotone"
            dataKey="count"
            stroke="#c80d0d"
            strokeWidth={2.5}
            fill="url(#donorGrad)"
            dot={{ r: 3, fill: "#c80d0d" }}
          />
        </AreaChart>
      </ResponsiveContainer>
    </div>
  );
}
