export type Role = "Student" | "Instructor" | "Admin";
export type Level = "Beginner" | "Intermediate" | "Advanced";
export type CourseStatus = "Draft" | "PendingReview" | "Published" | "Rejected";

export type User = {
  id: string;
  name: string;
  email: string;
  role: Role;
  avatarUrl?: string;
  bio?: string;
};

export type Lesson = {
  id: string;
  sectionId: string;
  courseId: string;
  title: string;
  description?: string;
  youTubeUrl?: string;
  youTubeVideoId?: string;
  youTubeThumbnailUrl?: string;
  durationSeconds?: number;
  order: number;
  aiSummary?: string;
};

export type Section = {
  id: string;
  title: string;
  order: number;
  lessons: Lesson[];
};

export type Course = {
  id: string;
  title: string;
  slug: string;
  shortDescription: string;
  description: string;
  instructorName: string;
  categoryName?: string;
  level: Level;
  language: string;
  thumbnailUrl?: string;
  status: CourseStatus;
  ratingAverage: number;
  ratingCount: number;
  enrolledCount: number;
  durationSeconds: number;
  tags: string[];
  sections: Section[];
};
