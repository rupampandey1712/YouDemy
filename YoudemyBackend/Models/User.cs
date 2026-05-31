using System;
using System.Collections.Generic;

namespace YoudemyBackend.Models
{
    public enum Role
    {
        Student,
        Instructor,
        Admin
    }

    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public Role Role { get; set; } = Role.Student;
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [System.Text.Json.Serialization.JsonIgnore] public ICollection<Course> CoursesTaught { get; set; } = new List<Course>();
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<CompletedLesson> CompletedLessons { get; set; } = new List<CompletedLesson>();
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<Note> Notes { get; set; } = new List<Note>();
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<AiConversation> AiConversations { get; set; } = new List<AiConversation>();
    }
}
