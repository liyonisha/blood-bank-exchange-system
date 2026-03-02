import { type ClassValue, clsx } from "clsx";
import { twMerge } from "tailwind-merge";

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

export const BLOOD_TYPE_LABELS: Record<string, string> = {
  APositive: "A+", ANegative: "A−",
  BPositive: "B+", BNegative: "B−",
  ABPositive: "AB+", ABNegative: "AB−",
  OPositive: "O+", ONegative: "O−",
};

export const PRIORITY_COLORS: Record<string, string> = {
  Routine:   "bg-green-100 text-green-800",
  Urgent:    "bg-yellow-100 text-yellow-800",
  Critical:  "bg-orange-100 text-orange-800",
  Emergency: "bg-red-100 text-red-800",
};

export const STATUS_COLORS: Record<string, string> = {
  Pending:   "bg-yellow-100 text-yellow-800",
  Approved:  "bg-blue-100 text-blue-800",
  Fulfilled: "bg-green-100 text-green-800",
  Rejected:  "bg-red-100 text-red-800",
  Cancelled: "bg-gray-100 text-gray-800",
  Expired:   "bg-gray-100 text-gray-600",
  Accepted:  "bg-blue-100 text-blue-800",
  Completed: "bg-green-100 text-green-800",
};

export function formatDate(date: string | undefined): string {
  if (!date) return "—";
  return new Date(date).toLocaleDateString("en-US", {
    year: "numeric", month: "short", day: "numeric",
  });
}

export function formatDateTime(date: string | undefined): string {
  if (!date) return "—";
  return new Date(date).toLocaleString("en-US", {
    year: "numeric", month: "short", day: "numeric",
    hour: "2-digit", minute: "2-digit",
  });
}
