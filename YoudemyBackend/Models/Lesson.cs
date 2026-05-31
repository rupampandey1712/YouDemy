using System;

namespace YoudemyBackend.Models
{
    public class Lesson
    {
        public Guid Id { get; set; }
        public Guid SectionId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Section? Section { get; set; }
        public Guid CourseId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Course? Course { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? YouTubeUrl { get; set; }
        public string? YouTubeVideoId { get; set; }
        public string? YouTubeThumbnailUrl { get; set; }
        public int? DurationSeconds { get; set; }
        public int Order { get; set; }
        public string? AiSummary { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [System.Text.Json.Serialization.JsonIgnore] public ICollection<LessonResource> Resources { get; set; } = new List<LessonResource>();
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    }
}
