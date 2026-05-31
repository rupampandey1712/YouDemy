using System;

namespace YoudemyBackend.Models
{
    public class CompletedLesson
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public User? User { get; set; }
        public Guid CourseId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Course? Course { get; set; }
        public Guid LessonId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Lesson? Lesson { get; set; }
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    }
}
