import { Card } from "@/components/ui/card";

export default function AdminCoursesPage() {
  return <main className="mx-auto max-w-6xl px-4 py-8"><h1 className="text-3xl font-black">Admin courses</h1><Card className="mt-6 p-8 text-sm text-ink/60">Pending reviews, approvals, rejections, and moderation actions are backed by /api/courses moderation routes.</Card></main>;
}
