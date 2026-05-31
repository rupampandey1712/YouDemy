"use client";

import { FormEvent, useEffect, useMemo, useState } from "react";
import Link from "next/link";
import { useParams } from "next/navigation";
import { Bot, CheckCircle2, FileText, ListVideo, MessageSquareText, NotebookPen, Sparkles } from "lucide-react";
import { Protected } from "@/components/protected";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { api } from "@/lib/api";
import { useAuth } from "@/lib/auth";
import type { Course, Lesson } from "@/lib/types";

type Tab = "notes" | "tutor" | "summary" | "quiz";

export default function LearnPage() {
  const { courseId, lessonId } = useParams<{ courseId: string; lessonId: string }>();
  const { token } = useAuth();
  const [course, setCourse] = useState<Course | null>(null);
  const [tab, setTab] = useState<Tab>("notes");
  const [notes, setNotes] = useState<{ id: string; content: string }[]>([]);
  const [output, setOutput] = useState("");

  useEffect(() => {
    api.courses()
      .then((courses) => setCourse(courses.find((item) => item.id === courseId) ?? null))
      .catch(() => setCourse(null));
  }, [courseId]);

  useEffect(() => {
    if (token) api.notes(lessonId, token).then(setNotes).catch(() => setNotes([]));
  }, [lessonId, token]);

  const lesson = useMemo<Lesson | undefined>(() => course?.sections.flatMap((section) => section.lessons).find((item) => item.id === lessonId), [course, lessonId]);

  async function complete() {
    if (token) await api.completeLesson(courseId, lessonId, token);
  }

  async function saveNote(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!token) return;
    const data = new FormData(event.currentTarget);
    await api.createNote(courseId, lessonId, String(data.get("note")), token);
    setNotes(await api.notes(lessonId, token));
    event.currentTarget.reset();
  }

  async function askTutor(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!token) return;
    const data = new FormData(event.currentTarget);
    const result = await api.aiChat(String(data.get("message")), courseId, lessonId, token);
    setOutput(result.content);
  }

  async function runAgent(kind: "summary" | "quiz") {
    if (!token) return;
    const result = kind === "summary" ? await api.summarize(lessonId, token) : await api.quiz(lessonId, token);
    setOutput(result.content);
  }

  return (
    <Protected>
      <main className="grid min-h-[calc(100vh-4rem)] lg:grid-cols-[320px_1fr]">
        <aside className="border-r border-ink/10 bg-white p-4">
          <div className="mb-4 flex items-center gap-2 font-black"><ListVideo size={18} /> Curriculum</div>
          <div className="space-y-4">
            {course?.sections.map((section) => (
              <div key={section.id}>
                <p className="mb-2 text-xs font-bold uppercase text-ink/45">{section.title}</p>
                <div className="space-y-2">
                  {section.lessons.map((item) => (
                    <Link key={item.id} href={`/learn/${course.id}/${item.id}`} className={`block rounded-md border p-3 text-sm ${item.id === lessonId ? "border-moss bg-oat" : "border-ink/10 hover:border-moss/40"}`}>
                      {item.title}
                    </Link>
                  ))}
                </div>
              </div>
            ))}
          </div>
        </aside>
        <section className="p-4 sm:p-6 lg:p-8">
          <div className="grid gap-6 xl:grid-cols-[1fr_420px]">
            <div>
              <div className="aspect-video overflow-hidden rounded-lg bg-ink">
                {lesson?.youTubeVideoId ? <iframe className="h-full w-full" src={`https://www.youtube.com/embed/${lesson.youTubeVideoId}`} title={lesson.title} allowFullScreen /> : null}
              </div>
              <div className="mt-5 flex flex-col justify-between gap-3 sm:flex-row sm:items-start">
                <div>
                  <h1 className="text-2xl font-black">{lesson?.title ?? "Lesson"}</h1>
                  <p className="mt-2 text-sm text-ink/65">{lesson?.description}</p>
                </div>
                <Button onClick={complete}><CheckCircle2 size={18} /> Mark complete</Button>
              </div>
            </div>
            <Card className="h-fit overflow-hidden">
              <div className="grid grid-cols-4 border-b border-ink/10 text-xs font-bold">
                {[
                  ["notes", NotebookPen],
                  ["tutor", Bot],
                  ["summary", FileText],
                  ["quiz", Sparkles]
                ].map(([name, Icon]) => (
                  <button key={String(name)} onClick={() => setTab(name as Tab)} className={`flex h-12 items-center justify-center gap-1 ${tab === name ? "bg-oat text-moss" : "hover:bg-ink/5"}`}><Icon size={15} /> {String(name)}</button>
                ))}
              </div>
              <div className="p-4">
                {tab === "notes" ? (
                  <div>
                    <form onSubmit={saveNote} className="flex gap-2">
                      <Input name="note" placeholder="Save a lesson note" required />
                      <Button>Save</Button>
                    </form>
                    <div className="mt-4 space-y-2">{notes.map((note) => <div key={note.id} className="rounded-md border border-ink/10 p-3 text-sm">{note.content}</div>)}</div>
                  </div>
                ) : null}
                {tab === "tutor" ? (
                  <form onSubmit={askTutor} className="space-y-3">
                    <Input name="message" placeholder="Ask about this lesson" required />
                    <Button><MessageSquareText size={16} /> Ask tutor</Button>
                  </form>
                ) : null}
                {tab === "summary" ? <Button onClick={() => runAgent("summary")}><FileText size={16} /> Generate summary</Button> : null}
                {tab === "quiz" ? <Button onClick={() => runAgent("quiz")}><Sparkles size={16} /> Generate quiz</Button> : null}
                {output ? <pre className="mt-4 max-h-[460px] overflow-auto whitespace-pre-wrap rounded-md bg-ink p-4 text-xs text-white">{output}</pre> : null}
              </div>
            </Card>
          </div>
        </section>
      </main>
    </Protected>
  );
}
