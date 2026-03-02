"use client";

import {
  LineChart, Line, XAxis, YAxis, CartesianGrid,
  Tooltip, ResponsiveContainer, Legend,
} from "recharts";
import { TrendItem } from "@/types";
import { format } from "date-fns";

interface Props {
  data: TrendItem[];
  title?: string;
}

export default function RequestTrendChart({ data, title = "Request Trend" }: Props) {
  const formatted = data.map((d) => ({
    ...d,
    date: format(new Date(d.date), "MMM d"),
  }));

  return (
    <div className="card p-5">
      <h3 className="text-sm font-semibold text-gray-700 mb-4">{title}</h3>
      <ResponsiveContainer width="100%" height={240}>
        <LineChart data={formatted} margin={{ top: 4, right: 16, bottom: 0, left: 0 }}>
          <CartesianGrid strokeDasharray="3 3" stroke="#f0f0f0" />
          <XAxis dataKey="date" tick={{ fontSize: 11 }} />
          <YAxis tick={{ fontSize: 11 }} />
          <Tooltip
            contentStyle={{ fontSize: 12, borderRadius: 8 }}
            labelStyle={{ fontWeight: 600 }}
          />
          <Line
            type="monotone"
            dataKey="count"
            stroke="#c80d0d"
            strokeWidth={2.5}
            dot={{ r: 3, fill: "#c80d0d" }}
            activeDot={{ r: 5 }}
            name="Requests"
          />
        </LineChart>
      </ResponsiveContainer>
    </div>
  );
}
