"use client";

import Link from "next/link";
import { BarChart3, PlusCircle, UsersRound } from "lucide-react";
import { Protected } from "@/components/protected";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

export default function InstructorDashboardPage() {
  return (
    <Protected roles={["Instructor", "Admin"]}>
      <main className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
        <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">
          <div>
            <h1 className="text-3xl font-black">Instructor dashboard</h1>
            <p className="text-sm text-ink/60">Create YouTube-powered courses and generate AI lesson assets.</p>
          </div>
          <Link href="/instructor/courses/new"><Button><PlusCircle size={18} /> New course</Button></Link>
        </div>
        <div className="mt-6 grid gap-4 md:grid-cols-3">
          {[["Draft courses", "3", PlusCircle], ["Enrolled students", "428", UsersRound], ["Avg rating", "4.7", BarChart3]].map(([label, value, Icon]) => (
            <Card key={String(label)} className="p-5">
              <Icon className="text-moss" size={20} />
              <p className="mt-4 text-3xl font-black">{value as string}</p>
              <p className="text-sm text-ink/60">{label as string}</p>
            </Card>
          ))}
        </div>
      </main>
    </Protected>
  );
}
