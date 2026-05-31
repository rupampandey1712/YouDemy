using System.ComponentModel.DataAnnotations;

namespace YoudemyBackend.DTOs
{
    public class CompleteLessonRequest
    {
        public Guid CourseId { get; set; }
        public Guid LessonId { get; set; }
    }

    public class ProgressResponse
    {
        public Guid CourseId { get; set; }
        public double ProgressPercent { get; set; }
        public Guid? LastLessonId { get; set; }
        public List<Guid> CompletedLessonIds { get; set; } = new();
    }

    public class UpsertNoteRequest
    {
        public Guid CourseId { get; set; }
        public Guid LessonId { get; set; }
        [Required]
        public string Content { get; set; } = string.Empty;
    }

    public class NoteResponse
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public Guid LessonId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
