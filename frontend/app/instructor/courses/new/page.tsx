"use client";

import { FormEvent, useState } from "react";
import { Youtube } from "lucide-react";
import { Protected } from "@/components/protected";
import { Card } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";

export default function NewCoursePage() {
  const [message, setMessage] = useState("");
  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setMessage("Course creation UI captured. Connect this form to POST /api/courses and lesson endpoints.");
  }
  return (
    <Protected roles={["Instructor", "Admin"]}>
      <main className="mx-auto max-w-3xl px-4 py-8">
        <h1 className="text-3xl font-black">Create course</h1>
        <Card className="mt-6 p-6">
          <form onSubmit={submit} className="space-y-4">
            <Input name="title" placeholder="Course title" required />
            <Input name="shortDescription" placeholder="Short description" required />
            <Input name="youtube" placeholder="First YouTube lesson URL" required />
            <Button><Youtube size={18} /> Save draft</Button>
          </form>
          {message ? <p className="mt-4 text-sm text-moss">{message}</p> : null}
        </Card>
      </main>
    </Protected>
  );
}
