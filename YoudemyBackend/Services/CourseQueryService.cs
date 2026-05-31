using Microsoft.EntityFrameworkCore;
using YoudemyBackend.Data;
using YoudemyBackend.DTOs.Courses;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;

namespace YoudemyBackend.Services
{
    public class CourseQueryService
    {
        private readonly ICourseRepository _courses;

        public CourseQueryService(ICourseRepository courses)
        {
            _courses = courses;
        }

        public IQueryable<Course> CoursesWithGraph(bool includeDeleted = false) => _courses.QueryWithGraph(includeDeleted);

        public CourseResponseDto ToDto(Course c) => new()
        {
            Id = c.Id,
            Title = c.Title,
            Slug = c.Slug,
            ShortDescription = c.ShortDescription,
            Description = c.Description,
            InstructorName = c.Instructor?.Name ?? "Youdemy Instructor",
            CategoryName = c.Category?.Name,
            Level = c.Level,
            Language = c.Language,
            ThumbnailUrl = c.ThumbnailUrl,
            Status = c.Status,
            RatingAverage = c.RatingAverage,
            RatingCount = c.RatingCount,
            EnrolledCount = c.EnrolledCount,
            DurationSeconds = c.Sections.SelectMany(s => s.Lessons).Sum(l => l.DurationSeconds ?? 0),
            Tags = c.Tags.Select(t => t.Tag).ToList(),
            Sections = c.Sections.OrderBy(s => s.Order).Select(s => new SectionDto
            {
                Id = s.Id,
                Title = s.Title,
                Order = s.Order,
                Lessons = s.Lessons.OrderBy(l => l.Order).Select(l => new LessonDto
                {
                    Id = l.Id,
                    SectionId = l.SectionId,
                    CourseId = l.CourseId,
                    Title = l.Title,
                    Description = l.Description,
                    YouTubeUrl = l.YouTubeUrl,
                    YouTubeVideoId = l.YouTubeVideoId,
                    YouTubeThumbnailUrl = l.YouTubeThumbnailUrl,
                    DurationSeconds = l.DurationSeconds,
                    Order = l.Order,
                    AiSummary = l.AiSummary
                }).ToList()
            }).ToList()
        };

        public static string Slugify(string value)
        {
            var slug = new string(value.ToLowerInvariant()
                .Select(ch => char.IsLetterOrDigit(ch) ? ch : '-')
                .ToArray());
            while (slug.Contains("--")) slug = slug.Replace("--", "-");
            return slug.Trim('-');
        }
    }
}
