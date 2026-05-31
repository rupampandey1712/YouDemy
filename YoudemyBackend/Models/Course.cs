using System;
using System.Collections.Generic;

namespace YoudemyBackend.Models
{
    public enum CourseStatus { Draft, PendingReview, Published, Rejected }
    public enum PriceType { Free, PaidPlaceholder }
    public enum Level { Beginner, Intermediate, Advanced }

    public class Course
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public Guid InstructorId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public User? Instructor { get; set; }
        public Guid? CategoryId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Category? Category { get; set; }
        public string Language { get; set; } = "en";
        public string? ThumbnailUrl { get; set; }
        public PriceType PriceType { get; set; } = PriceType.Free;
        public CourseStatus Status { get; set; } = CourseStatus.Draft;
        public double RatingAverage { get; set; }
        public int RatingCount { get; set; }
        public int EnrolledCount { get; set; }
        public Level Level { get; set; } = Level.Beginner;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; }

        [System.Text.Json.Serialization.JsonIgnore] public ICollection<CourseTag> Tags { get; set; } = new List<CourseTag>();
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<Section> Sections { get; set; } = new List<Section>();
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
