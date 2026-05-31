"use client";

import { FormEvent, useEffect, useState } from "react";
import Link from "next/link";
import { Compass, Route } from "lucide-react";
import { Protected } from "@/components/protected";
import { Card } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { api } from "@/lib/api";
import { useAuth } from "@/lib/auth";
import type { Course } from "@/lib/types";

export default function DashboardPage() {
  const { token, user } = useAuth();
  const [courses, setCourses] = useState<Course[]>([]);
  const [agentOutput, setAgentOutput] = useState("");

  useEffect(() => {
    if (token) api.enrollments(token).then(setCourses).catch(() => setCourses([]));
  }, [token]);

  async function askAgent(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!token) return;
    const data = new FormData(event.currentTarget);
    const result = await api.learningPath(String(data.get("goal")), token);
    setAgentOutput(result.content);
  }

  return (
    <Protected>
      <main className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
        <div className="mb-6">
          <h1 className="text-3xl font-black">Learning dashboard</h1>
          <p className="text-sm text-ink/60">Continue courses, ask agents for a roadmap, and pick the next lesson.</p>
        </div>
        <div className="grid gap-6 lg:grid-cols-[1fr_380px]">
          <section className="space-y-4">
            {courses.length ? courses.map((course) => {
              const lesson = course.sections[0]?.lessons[0];
              return (
                <Card key={course.id} className="flex flex-col justify-between gap-4 p-4 sm:flex-row sm:items-center">
                  <div>
                    <p className="text-xs font-bold uppercase text-moss">{course.level}</p>
                    <h2 className="text-lg font-black">{course.title}</h2>
                    <p className="text-sm text-ink/60">{course.shortDescription}</p>
                  </div>
                  {lesson ? <Link href={`/learn/${course.id}/${lesson.id}`}><Button>Continue</Button></Link> : null}
                </Card>
              );
            }) : <Card className="p-8 text-center text-sm text-ink/60">No enrollments yet. Browse courses to start learning, {user?.name}.</Card>}
          </section>
          <Card className="h-fit p-5">
            <div className="flex items-center gap-2"><Route size={18} className="text-moss" /><h2 className="font-black">Learning Path Agent</h2></div>
            <form onSubmit={askAgent} className="mt-4 space-y-3">
              <Input name="goal" placeholder="I want to learn Python for data science" required />
              <Button className="w-full"><Compass size={16} /> Generate roadmap</Button>
            </form>
            {agentOutput ? <pre className="mt-4 max-h-96 overflow-auto whitespace-pre-wrap rounded-md bg-ink p-4 text-xs text-white">{agentOutput}</pre> : null}
          </Card>
        </div>
      </main>
    </Protected>
  );
}
