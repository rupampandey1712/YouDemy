namespace YoudemyBackend.Models
{
    public enum ResourceType
    {
        Link,
        Pdf,
        Code,
        Other
    }

    public class LessonResource
    {
        public Guid Id { get; set; }
        public Guid LessonId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Lesson? Lesson { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public ResourceType Type { get; set; } = ResourceType.Link;
    }
}
