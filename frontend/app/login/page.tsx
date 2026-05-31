"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { FormEvent, useState } from "react";
import { useAuth } from "@/lib/auth";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Card } from "@/components/ui/card";

export default function LoginPage() {
  const { login } = useAuth();
  const router = useRouter();
  const [error, setError] = useState("");

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    setError("");
    try {
      await login(String(data.get("email")), String(data.get("password")));
      router.push("/dashboard");
    } catch (err) {
      setError(err instanceof Error ? err.message : "Login failed");
    }
  }

  return (
    <main className="mx-auto grid min-h-[calc(100vh-4rem)] max-w-md place-items-center px-4">
      <Card className="w-full p-6">
        <h1 className="text-2xl font-black">Log in</h1>
        <p className="mt-1 text-sm text-ink/60">Use student@youdemy.local / Password123! for seeded access.</p>
        <form onSubmit={submit} className="mt-6 space-y-4">
          <Input name="email" type="email" placeholder="Email" required />
          <Input name="password" type="password" placeholder="Password" required />
          {error ? <p className="text-sm text-rust">{error}</p> : null}
          <Button className="w-full">Continue</Button>
        </form>
        <p className="mt-4 text-center text-sm text-ink/60">No account? <Link className="font-bold text-moss" href="/signup">Sign up</Link></p>
      </Card>
    </main>
  );
}
