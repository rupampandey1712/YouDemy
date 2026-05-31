import Link from "next/link";
import { ShieldCheck } from "lucide-react";
import { Card } from "@/components/ui/card";

export default function AdminPage() {
  return (
    <main className="mx-auto max-w-7xl px-4 py-8">
      <div className="flex items-center gap-2"><ShieldCheck className="text-moss" /><h1 className="text-3xl font-black">Admin</h1></div>
      <div className="mt-6 grid gap-4 md:grid-cols-2">
        <Link href="/admin/courses"><Card className="p-6"><h2 className="font-black">Manage courses</h2><p className="text-sm text-ink/60">Approve, reject, and moderate course content.</p></Card></Link>
        <Link href="/admin/users"><Card className="p-6"><h2 className="font-black">Manage users</h2><p className="text-sm text-ink/60">Review students, instructors, and admins.</p></Card></Link>
      </div>
    </main>
  );
}
