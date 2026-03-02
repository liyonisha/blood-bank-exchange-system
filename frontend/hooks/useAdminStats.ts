import { useQuery } from "@tanstack/react-query";
import api from "@/lib/axios";
import { AdminDashboardStats } from "@/types";

export function useAdminStats() {
  return useQuery<AdminDashboardStats>({
    queryKey: ["admin", "stats"],
    queryFn: async () => {
      const res = await api.get<AdminDashboardStats>("/admin/dashboard");
      return res.data;
    },
  });
}
