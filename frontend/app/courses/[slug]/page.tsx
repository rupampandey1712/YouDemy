"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { CheckCircle2, Clock, PlayCircle, Star } from "lucide-react";
import { useParams, useRouter } from "next/navigation";
import { api } from "@/lib/api";
import { useAuth } from "@/lib/auth";
import type { Course } from "@/lib/types";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { minutes } from "@/lib/utils";

export default function CourseDetailPage() {
  const { slug } = useParams<{ slug: string }>();
  const { token } = useAuth();
  const router = useRouter();
  const [course, setCourse] = useState<Course | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    api.course(slug).then(setCourse).catch((err) => setError(err.message));
  }, [slug]);

  if (error) return <main className="mx-auto max-w-4xl p-8 text-rust">{error}</main>;
  if (!course) return <main className="mx-auto max-w-4xl p-8 text-ink/60">Loading course...</main>;
  const firstLesson = course.sections[0]?.lessons[0];

  async function enroll() {
    if (!token) return router.push("/login");
    await api.enroll(course!.id, token);
    if (firstLesson) router.push(`/learn/${course!.id}/${firstLesson.id}`);
  }

  return (
    <main>
      <section className="border-b border-ink/10 bg-oat">
        <div className="mx-auto grid max-w-7xl gap-8 px-4 py-10 sm:px-6 lg:grid-cols-[1fr_420px] lg:px-8">
          <div>
            <p className="text-sm font-bold uppercase text-rust">{course.categoryName} / {course.level}</p>
            <h1 className="mt-3 text-4xl font-black">{course.title}</h1>
            <p className="mt-4 max-w-3xl text-lg text-ink/70">{course.description}</p>
            <div className="mt-6 flex flex-wrap gap-4 text-sm text-ink/65">
              <span className="flex items-center gap-1"><Star className="fill-rust text-rust" size={16} /> {course.ratingAverage.toFixed(1)} ({course.ratingCount})</span>
              <span className="flex items-center gap-1"><Clock size={16} /> {minutes(course.durationSeconds)}</span>
              <span>Instructor: {course.instructorName}</span>
            </div>
            <Button className="mt-8" onClick={enroll}>Enroll free</Button>
          </div>
          <Card className="overflow-hidden">
            <div className="aspect-video bg-ink">{firstLesson?.youTubeVideoId ? <iframe className="h-full w-full" src={`https://www.youtube.com/embed/${firstLesson.youTubeVideoId}`} title={firstLesson.title} allowFullScreen /> : null}</div>
            <div className="p-4 text-sm text-ink/65">Preview the first YouTube lesson before enrolling.</div>
          </Card>
        </div>
      </section>
      <section className="mx-auto max-w-4xl px-4 py-8 sm:px-6 lg:px-8">
        <h2 className="mb-4 text-2xl font-black">Curriculum</h2>
        <div className="space-y-3">
          {course.sections.map((section) => (
            <Card key={section.id} className="p-4">
              <h3 className="font-black">{section.title}</h3>
              <div className="mt-3 space-y-2">
                {section.lessons.map((lesson) => (
                  <Link key={lesson.id} href={`/learn/${course.id}/${lesson.id}`} className="flex items-center justify-between rounded-md border border-ink/10 p-3 text-sm hover:border-moss">
                    <span className="flex items-center gap-2"><PlayCircle size={16} /> {lesson.title}</span>
                    <span className="flex items-center gap-1 text-ink/50"><CheckCircle2 size={14} /> {minutes(lesson.durationSeconds)}</span>
                  </Link>
                ))}
              </div>
            </Card>
          ))}
        </div>
      </section>
    </main>
  );
}
