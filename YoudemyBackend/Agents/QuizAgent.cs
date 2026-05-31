namespace YoudemyBackend.Agents
{
    public class QuizAgent : IAgent<LessonContext>
    {
        private readonly NvidiaNimClient _nim;

        public QuizAgent(NvidiaNimClient nim) => _nim = nim;

        public Task<string> RunAsync(LessonContext context, CancellationToken cancellationToken = default)
        {
            var prompt = $"""
            Build a short quiz for:
            Course: {context.CourseTitle}
            Lesson: {context.LessonTitle}
            Description: {context.Description}
            Summary: {context.Summary}

            Return JSON with title and questions. Include MCQ, true/false, and short-answer questions.
            Each question needs questionText, questionType, options, correctAnswer, and explanation.
            Use only the supplied context.
            """;
            return _nim.GenerateAsync("You generate fair educational quizzes from lesson context. Avoid facts not present in the context.", prompt, cancellationToken);
        }
    }
}
