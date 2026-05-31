namespace YoudemyBackend.Models
{
    public class Review
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public User? User { get; set; }
        public Guid CourseId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Course? Course { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
