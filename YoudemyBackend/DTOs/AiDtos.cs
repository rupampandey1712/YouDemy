namespace YoudemyBackend.DTOs
{
    public class AiChatRequest
    {
        public Guid? ConversationId { get; set; }
        public Guid? CourseId { get; set; }
        public Guid? LessonId { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class AiTextResponse
    {
        public Guid? ConversationId { get; set; }
        public string Content { get; set; } = string.Empty;
        public object? Data { get; set; }
    }

    public class LessonAiRequest
    {
        public Guid LessonId { get; set; }
        public string? Format { get; set; }
    }

    public class LearningPathRequest
    {
        public string Goal { get; set; } = string.Empty;
        public string SkillLevel { get; set; } = "Beginner";
        public int WeeklyHours { get; set; } = 5;
    }

    public class RecommendCoursesRequest
    {
        public string Goal { get; set; } = string.Empty;
        public string? SkillLevel { get; set; }
        public List<string> Interests { get; set; } = new();
    }
}
