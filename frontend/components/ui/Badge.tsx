import { cn } from "@/lib/utils";

interface Props {
  children: React.ReactNode;
  className?: string;
  variant?: "default" | "success" | "warning" | "danger" | "info" | "gray";
}

const variants = {
  default: "bg-blood-100 text-blood-800",
  success: "bg-green-100 text-green-800",
  warning: "bg-yellow-100 text-yellow-800",
  danger:  "bg-red-100 text-red-800",
  info:    "bg-blue-100 text-blue-800",
  gray:    "bg-gray-100 text-gray-700",
};

export default function Badge({ children, className, variant = "default" }: Props) {
  return (
    <span className={cn("badge", variants[variant], className)}>
      {children}
    </span>
  );
}
