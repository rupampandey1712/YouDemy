using System;
using System.ComponentModel.DataAnnotations;
using YoudemyBackend.Models;

namespace YoudemyBackend.DTOs.Courses
{
    public class CreateCourseDto
    {
        [Required, MinLength(4)]
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid? CategoryId { get; set; }
        public string Language { get; set; } = "English";
        public Level Level { get; set; } = Level.Beginner;
        public string? ThumbnailUrl { get; set; }
        public List<string> Tags { get; set; } = new();
    }

    public class UpdateCourseDto : CreateCourseDto
    {
        public CourseStatus? Status { get; set; }
    }

    public class CourseListQuery
    {
        public string? Search { get; set; }
        public Guid? CategoryId { get; set; }
        public Level? Level { get; set; }
        public string? Topic { get; set; }
        public double? MinRating { get; set; }
        public int? MaxDurationSeconds { get; set; }
    }

    public class CourseResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string InstructorName { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public Level Level { get; set; }
        public string Language { get; set; } = "English";
        public string? ThumbnailUrl { get; set; }
        public CourseStatus Status { get; set; }
        public double RatingAverage { get; set; }
        public int RatingCount { get; set; }
        public int EnrolledCount { get; set; }
        public int DurationSeconds { get; set; }
        public List<string> Tags { get; set; } = new();
        public List<SectionDto> Sections { get; set; } = new();
    }

    public class SectionDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Order { get; set; }
        public List<LessonDto> Lessons { get; set; } = new();
    }

    public class LessonDto
    {
        public Guid Id { get; set; }
        public Guid SectionId { get; set; }
        public Guid CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? YouTubeUrl { get; set; }
        public string? YouTubeVideoId { get; set; }
        public string? YouTubeThumbnailUrl { get; set; }
        public int? DurationSeconds { get; set; }
        public int Order { get; set; }
        public string? AiSummary { get; set; }
    }

    public class CreateSectionDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    public class CreateLessonDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public string YouTubeUrl { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    public class AddLessonResourceDto
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public ResourceType Type { get; set; } = ResourceType.Link;
    }
}
