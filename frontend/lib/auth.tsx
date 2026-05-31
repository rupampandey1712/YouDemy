"use client";

import { createContext, useContext, useEffect, useMemo, useState } from "react";
import { api } from "@/lib/api";
import type { User } from "@/lib/types";

type AuthContextValue = {
  user: User | null;
  token: string | null;
  loading: boolean;
  login: (email: string, password: string) => Promise<void>;
  signup: (name: string, email: string, password: string) => Promise<void>;
  logout: () => void;
};

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [token, setToken] = useState<string | null>(null);
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const stored = localStorage.getItem("youdemy_token");
    if (!stored) {
      setLoading(false);
      return;
    }
    setToken(stored);
    api.me(stored).then(setUser).catch(() => localStorage.removeItem("youdemy_token")).finally(() => setLoading(false));
  }, []);

  const value = useMemo<AuthContextValue>(() => ({
    user,
    token,
    loading,
    async login(email, password) {
      const response = await api.login(email, password);
      localStorage.setItem("youdemy_token", response.token);
      setToken(response.token);
      setUser(response.user);
    },
    async signup(name, email, password) {
      const response = await api.signup(name, email, password);
      localStorage.setItem("youdemy_token", response.token);
      setToken(response.token);
      setUser(response.user);
    },
    logout() {
      localStorage.removeItem("youdemy_token");
      setToken(null);
      setUser(null);
    }
  }), [loading, token, user]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const value = useContext(AuthContext);
  if (!value) throw new Error("useAuth must be used inside AuthProvider");
  return value;
}
