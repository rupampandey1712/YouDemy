"use client";

import { useEffect, useMemo, useState } from "react";
import { Search, SlidersHorizontal } from "lucide-react";
import { api } from "@/lib/api";
import type { Course } from "@/lib/types";
import { CourseCard } from "@/components/course-card";
import { Input } from "@/components/ui/input";
import { SkeletonGrid } from "@/components/skeleton";

export default function CoursesPage() {
  const [courses, setCourses] = useState<Course[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState("");
  const [level, setLevel] = useState("");

  useEffect(() => {
    api.courses()
      .then(setCourses)
      .catch(() => setCourses([]))
      .finally(() => setLoading(false));
  }, []);

  const filtered = useMemo(() => courses.filter((course) =>
    (!search || `${course.title} ${course.shortDescription} ${course.tags.join(" ")}`.toLowerCase().includes(search.toLowerCase())) &&
    (!level || course.level === level)
  ), [courses, search, level]);

  return (
    <main className="mx-auto grid max-w-7xl gap-6 px-4 py-8 sm:px-6 lg:grid-cols-[260px_1fr] lg:px-8">
      <aside className="h-fit rounded-lg border border-ink/10 bg-white p-4">
        <div className="mb-4 flex items-center gap-2 font-black"><SlidersHorizontal size={18} /> Filters</div>
        <label className="text-xs font-bold uppercase text-ink/50">Difficulty</label>
        <select className="mt-2 h-10 w-full rounded-md border border-ink/15 bg-white px-3 text-sm" value={level} onChange={(event) => setLevel(event.target.value)}>
          <option value="">All levels</option>
          <option>Beginner</option>
          <option>Intermediate</option>
          <option>Advanced</option>
        </select>
      </aside>
      <section>
        <div className="mb-5 flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-3xl font-black">Course catalog</h1>
            <p className="text-sm text-ink/60">Search YouTube-powered courses with AI learning support.</p>
          </div>
          <div className="relative w-full sm:max-w-sm">
            <Search className="absolute left-3 top-3 text-ink/40" size={16} />
            <Input className="pl-9" placeholder="Search by topic or title" value={search} onChange={(event) => setSearch(event.target.value)} />
          </div>
        </div>
        {loading ? <SkeletonGrid /> : filtered.length ? (
          <div className="grid gap-5 md:grid-cols-2 xl:grid-cols-3">{filtered.map((course) => <CourseCard key={course.id} course={course} />)}</div>
        ) : (
          <div className="rounded-lg border border-dashed border-ink/20 bg-white p-10 text-center text-sm text-ink/60">No courses match these filters.</div>
        )}
      </section>
    </main>
  );
}
