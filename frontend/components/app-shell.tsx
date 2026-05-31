"use client";

import Link from "next/link";
import { BookOpen, LayoutDashboard, LogOut, ShieldCheck, UserRoundCog } from "lucide-react";
import { useAuth } from "@/lib/auth";
import { Button } from "@/components/ui/button";

export function AppShell({ children }: { children: React.ReactNode }) {
  const { user, logout } = useAuth();
  return (
    <div className="min-h-screen bg-linen">
      <header className="sticky top-0 z-30 border-b border-ink/10 bg-linen/95 backdrop-blur">
        <div className="mx-auto flex h-16 max-w-7xl items-center justify-between px-4 sm:px-6 lg:px-8">
          <Link href="/" className="flex items-center gap-2 text-lg font-black tracking-normal">
            <span className="grid h-9 w-9 place-items-center rounded-md bg-ink text-white"><BookOpen size={18} /></span>
            Youdemy
          </Link>
          <nav className="hidden items-center gap-5 text-sm font-medium text-ink/70 md:flex">
            <Link href="/courses">Courses</Link>
            <Link href="/dashboard">Dashboard</Link>
            <Link href="/instructor/dashboard">Instructor</Link>
            <Link href="/admin">Admin</Link>
          </nav>
          <div className="flex items-center gap-2">
            {user ? (
              <>
                <span className="hidden items-center gap-2 text-sm text-ink/70 sm:flex">
                  {user.role === "Admin" ? <ShieldCheck size={16} /> : <UserRoundCog size={16} />}
                  {user.name}
                </span>
                <Button variant="ghost" onClick={logout} aria-label="Log out"><LogOut size={18} /></Button>
              </>
            ) : (
              <>
                <Link href="/login"><Button variant="ghost">Log in</Button></Link>
                <Link href="/signup"><Button>Sign up</Button></Link>
              </>
            )}
          </div>
        </div>
      </header>
      {children}
    </div>
  );
}
