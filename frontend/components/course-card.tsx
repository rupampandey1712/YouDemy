import Image from "next/image";
import Link from "next/link";
import { Clock, Star, Users } from "lucide-react";
import type { Course } from "@/lib/types";
import { Card } from "@/components/ui/card";
import { minutes } from "@/lib/utils";

export function CourseCard({ course }: { course: Course }) {
  return (
    <Link href={`/courses/${course.slug}`}>
      <Card className="h-full overflow-hidden transition hover:-translate-y-0.5 hover:border-moss/50">
        <div className="relative aspect-video bg-oat">
          {course.thumbnailUrl ? <Image src={course.thumbnailUrl} alt="" fill className="object-cover" /> : null}
        </div>
        <div className="space-y-3 p-4">
          <div className="flex flex-wrap gap-2 text-xs font-semibold uppercase text-moss">
            <span>{course.level}</span>
            {course.categoryName ? <span>{course.categoryName}</span> : null}
          </div>
          <div>
            <h3 className="line-clamp-2 text-base font-black">{course.title}</h3>
            <p className="mt-1 line-clamp-2 text-sm text-ink/65">{course.shortDescription}</p>
          </div>
          <div className="flex flex-wrap items-center gap-3 text-xs text-ink/60">
            <span className="flex items-center gap-1"><Star size={14} className="fill-rust text-rust" />{course.ratingAverage.toFixed(1)}</span>
            <span className="flex items-center gap-1"><Users size={14} />{course.enrolledCount}</span>
            <span className="flex items-center gap-1"><Clock size={14} />{minutes(course.durationSeconds)}</span>
          </div>
        </div>
      </Card>
    </Link>
  );
}
