namespace YoudemyBackend.Models
{
    public enum QuestionType
    {
        MCQ,
        TrueFalse,
        ShortAnswer
    }

    public class Quiz
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Course? Course { get; set; }
        public Guid? LessonId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Lesson? Lesson { get; set; }
        public bool GeneratedByAi { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<QuizQuestion> Questions { get; set; } = new List<QuizQuestion>();
    }

    public class QuizQuestion
    {
        public Guid Id { get; set; }
        public Guid QuizId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Quiz? Quiz { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public QuestionType QuestionType { get; set; } = QuestionType.MCQ;
        public string OptionsJson { get; set; } = "[]";
        public string CorrectAnswer { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    public class QuizAttempt
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public User? User { get; set; }
        public Guid QuizId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Quiz? Quiz { get; set; }
        public double Score { get; set; }
        public string? Feedback { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [System.Text.Json.Serialization.JsonIgnore] public ICollection<QuizAttemptAnswer> Answers { get; set; } = new List<QuizAttemptAnswer>();
    }

    public class QuizAttemptAnswer
    {
        public Guid Id { get; set; }
        public Guid QuizAttemptId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public QuizAttempt? QuizAttempt { get; set; }
        public Guid QuestionId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public QuizQuestion? Question { get; set; }
        public string UserAnswer { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
