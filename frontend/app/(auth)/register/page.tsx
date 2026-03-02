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

const schema = z.object({
  fullName:    z.string().min(2, "Full name is required"),
  email:       z.string().email("Invalid email"),
  password:    z.string().min(8, "Password must be at least 8 characters")
                .regex(/[A-Z]/, "Must contain an uppercase letter")
                .regex(/[0-9]/, "Must contain a number")
                .regex(/[^A-Za-z0-9]/, "Must contain a special character"),
  role:        z.enum(["Donor", "HospitalAdmin", "Doctor"]),
  bloodType:   z.string().optional(),
  dateOfBirth: z.string().optional(),
  weight:      z.coerce.number().optional(),
  phone:       z.string().optional(),
}).superRefine((data, ctx) => {
  if (data.role !== "Donor") return;

  if (!data.bloodType) {
    ctx.addIssue({ code: "custom", path: ["bloodType"], message: "Blood type is required" });
  }

  if (!data.dateOfBirth) {
    ctx.addIssue({ code: "custom", path: ["dateOfBirth"], message: "Date of birth is required" });
  } else {
    const age = (Date.now() - new Date(data.dateOfBirth).getTime()) / (365.25 * 24 * 60 * 60 * 1000);
    if (age < 18) ctx.addIssue({ code: "custom", path: ["dateOfBirth"], message: "Donor must be at least 18 years old" });
    if (age > 65) ctx.addIssue({ code: "custom", path: ["dateOfBirth"], message: "Donor must be 65 years old or younger" });
  }

  if (data.weight === undefined || data.weight === null || data.weight < 50) {
    ctx.addIssue({ code: "custom", path: ["weight"], message: "Weight must be at least 50 kg" });
  }
});

type FormData = z.infer<typeof schema>;

const BLOOD_TYPES = [
  "APositive","ANegative","BPositive","BNegative",
  "ABPositive","ABNegative","OPositive","ONegative",
];

const BLOOD_TYPE_LABELS: Record<string, string> = {
  APositive: "A+", ANegative: "A-", BPositive: "B+", BNegative: "B-",
  ABPositive: "AB+", ABNegative: "AB-", OPositive: "O+", ONegative: "O-",
};

export default function RegisterPage() {
  const router = useRouter();
  const [showPw, setShowPw] = useState(false);

  const {
    register,
    handleSubmit,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: { role: "Donor" },
  });

  const role = watch("role");

  const onSubmit = async (data: FormData) => {
    try {
      const payload: Record<string, unknown> = {
        email:    data.email,
        password: data.password,
        fullName: data.fullName,
        role:     data.role,
        phone:    data.phone || "",
        latitude: 0,
        longitude: 0,
      };

      if (data.role === "Donor") {
        payload.bloodType   = data.bloodType;
        payload.dateOfBirth = data.dateOfBirth;
        payload.weight      = data.weight;
      }

      await api.post<AuthResponse>("/auth/register", payload);
      toast.success("Account created! Please sign in.");
      router.push("/login");
    } catch (err: unknown) {
      const msg =
        (err as { response?: { data?: { errors?: Record<string, string[]> } } })
          ?.response?.data?.errors;
      if (msg) {
        const first = Object.values(msg).flat()[0];
        toast.error(first ?? "Registration failed");
      } else {
        toast.error("Registration failed. Please try again.");
      }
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
          <h1 className="text-4xl font-bold mb-4">Join BloodBank</h1>
          <p className="text-blood-100 text-lg leading-relaxed">
            Register as a donor, hospital admin, or doctor and help save lives every day.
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
      <div className="flex flex-1 flex-col justify-center px-8 py-12 sm:px-12 bg-white overflow-y-auto">
        <div className="mx-auto w-full max-w-sm">
          <div className="flex items-center gap-2 mb-8">
            <Droplets className="h-7 w-7 text-blood-600" />
            <span className="text-xl font-bold text-gray-900">BloodBank</span>
          </div>

          <h2 className="text-2xl font-bold text-gray-900 mb-1">Create account</h2>
          <p className="text-sm text-gray-500 mb-8">Fill in your details to get started</p>

          <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">

            {/* Full Name */}
            <div>
              <label className="label">Full Name</label>
              <input
                {...register("fullName")}
                type="text"
                placeholder="John Doe"
                className="input"
              />
              {errors.fullName && (
                <p className="mt-1 text-xs text-red-600">{errors.fullName.message}</p>
              )}
            </div>

            {/* Email */}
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

            {/* Password */}
            <div>
              <label className="label">Password</label>
              <div className="relative">
                <input
                  {...register("password")}
                  type={showPw ? "text" : "password"}
                  placeholder="••••••••"
                  className="input pr-10"
                  autoComplete="new-password"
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

            {/* Role */}
            <div>
              <label className="label">I am a</label>
              <select {...register("role")} className="input">
                <option value="Donor">Donor</option>
                <option value="HospitalAdmin">Hospital Admin</option>
                <option value="Doctor">Doctor</option>
              </select>
            </div>

            {/* Phone */}
            <div>
              <label className="label">Phone <span className="text-gray-400 font-normal">(optional)</span></label>
              <input
                {...register("phone")}
                type="tel"
                placeholder="+1234567890"
                className="input"
              />
            </div>

            {/* Donor-only fields */}
            {role === "Donor" && (
              <>
                <div>
                  <label className="label">Blood Type</label>
                  <select {...register("bloodType")} className="input">
                    <option value="">Select blood type</option>
                    {BLOOD_TYPES.map((bt) => (
                      <option key={bt} value={bt}>{BLOOD_TYPE_LABELS[bt]}</option>
                    ))}
                  </select>
                  {errors.bloodType && (
                    <p className="mt-1 text-xs text-red-600">{errors.bloodType.message}</p>
                  )}
                </div>

                <div>
                  <label className="label">Date of Birth</label>
                  <input
                    {...register("dateOfBirth")}
                    type="date"
                    className="input"
                    max={new Date().toISOString().split("T")[0]}
                  />
                </div>

                <div>
                  <label className="label">Weight (kg)</label>
                  <input
                    {...register("weight")}
                    type="number"
                    placeholder="70"
                    min={50}
                    className="input"
                  />
                </div>
              </>
            )}

            <button
              type="submit"
              disabled={isSubmitting}
              className="btn-primary w-full py-2.5 mt-2"
            >
              {isSubmitting ? (
                <span className="flex items-center justify-center gap-2">
                  <span className="h-4 w-4 animate-spin rounded-full border-2 border-white border-t-transparent" />
                  Creating account…
                </span>
              ) : "Create account"}
            </button>
          </form>

          <p className="mt-6 text-center text-sm text-gray-500">
            Already have an account?{" "}
            <Link href="/login" className="text-blood-600 font-medium hover:underline">
              Sign in
            </Link>
          </p>

          <p className="mt-6 text-center text-xs text-gray-400">
            Healthcare Blood Bank Management System © 2025
          </p>
        </div>
      </div>
    </div>
  );
}
