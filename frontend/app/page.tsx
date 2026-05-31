import Link from "next/link";
import { ArrowRight, Bot, Route, Sparkles } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { api } from "@/lib/api";
import { CourseCard } from "@/components/course-card";

export default async function HomePage() {
  const courses = await api.courses().catch(() => []);
  return (
    <main>
      <section className="border-b border-ink/10 bg-[linear-gradient(180deg,#fbfaf7_0%,#f4efe6_100%)]">
        <div className="mx-auto grid min-h-[520px] max-w-7xl gap-8 px-4 py-12 sm:px-6 lg:grid-cols-[1fr_420px] lg:px-8">
          <div className="flex flex-col justify-center">
            <p className="mb-4 text-sm font-bold uppercase text-rust">Agentic learning from trusted YouTube lessons</p>
            <h1 className="max-w-3xl text-4xl font-black leading-tight sm:text-6xl">Youdemy</h1>
            <p className="mt-5 max-w-2xl text-lg text-ink/70">Build courses from YouTube embeds, enroll students, track progress, and let NVIDIA NIM-powered agents summarize lessons, tutor students, generate quizzes, and plan what to learn next.</p>
            <div className="mt-8 flex flex-wrap gap-3">
              <Link href="/courses"><Button>Browse courses <ArrowRight size={18} /></Button></Link>
              <Link href="/dashboard"><Button variant="secondary">Open dashboard</Button></Link>
            </div>
          </div>
          <Card className="self-center p-5">
            <div className="aspect-video overflow-hidden rounded-md bg-ink">
              <iframe className="h-full w-full" src="https://www.youtube.com/embed/rfscVS0vtbw" title="Sample YouTube lesson" allowFullScreen />
            </div>
            <div className="mt-5 grid gap-3">
              {[
                ["Tutor Agent", "Answers from lesson context, notes, and metadata.", Bot],
                ["Learning Path", "Turns a goal into ordered milestones.", Route],
                ["Quiz Agent", "Generates answer keys and explanations.", Sparkles]
              ].map(([title, body, Icon]) => (
                <div key={String(title)} className="flex gap-3 rounded-md border border-ink/10 p-3">
                  <Icon className="mt-0.5 text-moss" size={18} />
                  <div><p className="text-sm font-bold">{title as string}</p><p className="text-sm text-ink/60">{body as string}</p></div>
                </div>
              ))}
            </div>
          </Card>
        </div>
      </section>
      <section className="mx-auto max-w-7xl px-4 py-10 sm:px-6 lg:px-8">
        <div className="mb-5 flex items-center justify-between">
          <h2 className="text-2xl font-black">Featured courses</h2>
          <Link className="text-sm font-bold text-moss" href="/courses">View all</Link>
        </div>
        <div className="grid gap-5 md:grid-cols-2 xl:grid-cols-3">
          {courses.slice(0, 3).map((course) => <CourseCard key={course.id} course={course} />)}
        </div>
      </section>
    </main>
  );
}
