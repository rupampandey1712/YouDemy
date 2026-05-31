import { clsx, type ClassValue } from "clsx";
import { twMerge } from "tailwind-merge";

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

export function minutes(seconds?: number | null) {
  if (!seconds) return "Self-paced";
  const value = Math.max(1, Math.round(seconds / 60));
  return value >= 60 ? `${Math.floor(value / 60)}h ${value % 60}m` : `${value}m`;
}
