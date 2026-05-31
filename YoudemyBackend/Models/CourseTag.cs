namespace YoudemyBackend.Models
{
    public class CourseTag
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Course? Course { get; set; }
        public string Tag { get; set; } = string.Empty;
    }
}
