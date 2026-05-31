import Link from "next/link";
import { PlusCircle } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";

export default function InstructorCoursesPage() {
  return (
    <main className="mx-auto max-w-5xl px-4 py-8">
      <div className="flex items-center justify-between">
        <h1 className="text-3xl font-black">Instructor courses</h1>
        <Link href="/instructor/courses/new"><Button><PlusCircle size={18} /> New</Button></Link>
      </div>
      <Card className="mt-6 p-8 text-sm text-ink/60">Use the backend course endpoints to list, edit, publish, and organize lessons. The create screen is ready for API wiring.</Card>
    </main>
  );
}
