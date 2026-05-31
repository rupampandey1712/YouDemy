namespace YoudemyBackend.Models
{
    public enum AiMessageRole
    {
        User,
        Assistant,
        System
    }

    public class AiConversation
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public User? User { get; set; }
        public Guid? CourseId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Course? Course { get; set; }
        public Guid? LessonId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Lesson? Lesson { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<AiMessage> Messages { get; set; } = new List<AiMessage>();
    }

    public class AiMessage
    {
        public Guid Id { get; set; }
        public Guid ConversationId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public AiConversation? Conversation { get; set; }
        public AiMessageRole Role { get; set; } = AiMessageRole.User;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
