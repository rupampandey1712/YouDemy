using System;

namespace YoudemyBackend.Models
{
    public class Enrollment
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public User? User { get; set; }
        public Guid CourseId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Course? Course { get; set; }
        public double ProgressPercent { get; set; }
        public Guid? LastLessonId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Lesson? LastLesson { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
