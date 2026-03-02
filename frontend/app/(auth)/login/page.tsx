"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import toast from "react-hot-toast";
import { Droplets, Eye, EyeOff } from "lucide-react";
import Link from "next/link";
import api from "@/lib/axios";
import { useAuth } from "@/context/AuthContext";
import { AuthResponse } from "@/types";

const schema = z.object({
  email:    z.string().email("Invalid email"),
  password: z.string().min(1, "Password is required"),
});

type FormData = z.infer<typeof schema>;

export default function LoginPage() {
  const router = useRouter();
  const { login } = useAuth();
  const [showPw, setShowPw] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<FormData>({ resolver: zodResolver(schema) });

  const onSubmit = async (data: FormData) => {
    try {
      const res = await api.post<AuthResponse>("/auth/login", data);
      login(res.data);
      toast.success(`Welcome back, ${res.data.email}!`);
      switch (res.data.role) {
        case "SuperAdmin":    router.push("/admin"); break;
        case "HospitalAdmin": router.push("/hospital"); break;
        case "Doctor":        router.push("/hospital"); break;
        case "Donor":         router.push("/donor"); break;
      }
    } catch {
      toast.error("Invalid email or password");
    }
  };

  return (
    <div className="min-h-screen flex">
      {/* Left panel */}
      <div className="hidden lg:flex flex-1 bg-gradient-to-br from-blood-700 to-blood-950 items-center justify-center p-12">
        <div className="max-w-md text-center text-white">
          <div className="flex justify-center mb-6">
            <div className="p-4 rounded-2xl bg-white/10 backdrop-blur">
              <Droplets className="h-16 w-16 text-white" />
            </div>
          </div>
          <h1 className="text-4xl font-bold mb-4">BloodBank System</h1>
          <p className="text-blood-100 text-lg leading-relaxed">
            Healthcare Blood Bank Management — connecting hospitals, donors, and life-saving resources in real time.
          </p>
          <div className="mt-10 grid grid-cols-3 gap-4 text-center">
            {[
              { label: "Hospitals", value: "50+" },
              { label: "Donors",    value: "2K+" },
              { label: "Saved",     value: "10K+" },
            ].map((s) => (
              <div key={s.label} className="p-3 rounded-xl bg-white/10">
                <div className="text-2xl font-bold">{s.value}</div>
                <div className="text-xs text-blood-100 mt-1">{s.label}</div>
              </div>
            ))}
          </div>
        </div>
      </div>

      {/* Right panel */}
      <div className="flex flex-1 flex-col justify-center px-8 py-12 sm:px-12 bg-white">
        <div className="mx-auto w-full max-w-sm">
          <div className="flex items-center gap-2 mb-8">
            <Droplets className="h-7 w-7 text-blood-600" />
            <span className="text-xl font-bold text-gray-900">BloodBank</span>
          </div>

          <h2 className="text-2xl font-bold text-gray-900 mb-1">Sign in</h2>
          <p className="text-sm text-gray-500 mb-8">Enter your credentials to access the system</p>

          <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
            <div>
              <label className="label">Email address</label>
              <input
                {...register("email")}
                type="email"
                placeholder="you@example.com"
                className="input"
                autoComplete="email"
              />
              {errors.email && (
                <p className="mt-1 text-xs text-red-600">{errors.email.message}</p>
              )}
            </div>

            <div>
              <label className="label">Password</label>
              <div className="relative">
                <input
                  {...register("password")}
                  type={showPw ? "text" : "password"}
                  placeholder="••••••••"
                  className="input pr-10"
                  autoComplete="current-password"
                />
                <button
                  type="button"
                  onClick={() => setShowPw(!showPw)}
                  className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-gray-600"
                >
                  {showPw ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
                </button>
              </div>
              {errors.password && (
                <p className="mt-1 text-xs text-red-600">{errors.password.message}</p>
              )}
            </div>

            <button
              type="submit"
              disabled={isSubmitting}
              className="btn-primary w-full py-2.5"
            >
              {isSubmitting ? (
                <span className="flex items-center gap-2">
                  <span className="h-4 w-4 animate-spin rounded-full border-2 border-white border-t-transparent" />
                  Signing in…
                </span>
              ) : "Sign in"}
            </button>
          </form>

          <p className="mt-6 text-center text-sm text-gray-500">
            Don&apos;t have an account?{" "}
            <Link href="/register" className="text-blood-600 font-medium hover:underline">
              Create one
            </Link>
          </p>

          <p className="mt-4 text-center text-xs text-gray-400">
            Healthcare Blood Bank Management System © 2025
          </p>
        </div>
      </div>
    </div>
  );
}
