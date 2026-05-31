import type { Course, User } from "@/lib/types";

const API_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5112";

type RequestOptions = RequestInit & { token?: string | null };

async function request<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const headers = new Headers(options.headers);
  headers.set("Content-Type", "application/json");
  if (options.token) headers.set("Authorization", `Bearer ${options.token}`);
  let response: Response;
  try {
    response = await fetch(`${API_URL}${path}`, { ...options, headers, cache: "no-store" });
  } catch (error) {
    throw new Error(`Unable to reach API at ${API_URL}. Make sure the backend is running. ${error instanceof Error ? error.message : ""}`.trim());
  }
  if (!response.ok) {
    const text = await response.text();
    throw new Error(text || `Request failed: ${response.status}`);
  }
  if (response.status === 204) return undefined as T;
  return response.json() as Promise<T>;
}

export const api = {
  login: (email: string, password: string) => request<{ token: string; user: User }>("/api/auth/login", { method: "POST", body: JSON.stringify({ email, password }) }),
  signup: (name: string, email: string, password: string) => request<{ token: string; user: User }>("/api/auth/signup", { method: "POST", body: JSON.stringify({ name, email, password }) }),
  me: (token: string) => request<User>("/api/auth/me", { token }),
  courses: (query = "") => request<Course[]>(`/api/courses${query}`),
  course: (slug: string) => request<Course>(`/api/courses/${slug}`),
  enroll: (courseId: string, token: string) => request(`/api/courses/${courseId}/enroll`, { method: "POST", token }),
  completeLesson: (courseId: string, lessonId: string, token: string) => request("/api/progress/complete-lesson", { method: "POST", token, body: JSON.stringify({ courseId, lessonId }) }),
  progress: (courseId: string, token: string) => request<{ progressPercent: number; lastLessonId?: string; completedLessonIds: string[] }>(`/api/progress/${courseId}`, { token }),
  enrollments: (token: string) => request<Course[]>("/api/me/enrollments", { token }),
  notes: (lessonId: string, token: string) => request<{ id: string; content: string }[]>(`/api/notes/lesson/${lessonId}`, { token }),
  createNote: (courseId: string, lessonId: string, content: string, token: string) => request("/api/notes", { method: "POST", token, body: JSON.stringify({ courseId, lessonId, content }) }),
  aiChat: (message: string, courseId: string, lessonId: string, token: string) => request<{ content: string }>("/api/ai/chat", { method: "POST", token, body: JSON.stringify({ message, courseId, lessonId }) }),
  summarize: (lessonId: string, token: string) => request<{ content: string }>("/api/ai/summarize-lesson", { method: "POST", token, body: JSON.stringify({ lessonId, format: "concise" }) }),
  quiz: (lessonId: string, token: string) => request<{ content: string }>("/api/ai/generate-quiz", { method: "POST", token, body: JSON.stringify({ lessonId }) }),
  learningPath: (goal: string, token: string) => request<{ content: string }>("/api/ai/create-learning-path", { method: "POST", token, body: JSON.stringify({ goal, skillLevel: "Beginner", weeklyHours: 5 }) }),
  recommend: (goal: string, token: string) => request<{ content: string }>("/api/ai/recommend-courses", { method: "POST", token, body: JSON.stringify({ goal }) })
};
