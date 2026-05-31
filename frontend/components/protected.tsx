"use client";

import { useRouter } from "next/navigation";
import { useEffect } from "react";
import { useAuth } from "@/lib/auth";
import type { Role } from "@/lib/types";

export function Protected({ roles, children }: { roles?: Role[]; children: React.ReactNode }) {
  const { user, loading } = useAuth();
  const router = useRouter();
  useEffect(() => {
    if (!loading && !user) router.replace("/login");
    if (!loading && user && roles && !roles.includes(user.role)) router.replace("/dashboard");
  }, [loading, user, roles, router]);
  if (loading || !user || (roles && !roles.includes(user.role))) return <main className="mx-auto max-w-7xl p-8 text-sm text-ink/60">Loading workspace...</main>;
  return <>{children}</>;
}
