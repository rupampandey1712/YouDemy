namespace YoudemyBackend.Agents
{
    public class ProgressCoachAgent : IAgent<ProgressContext>
    {
        private readonly NvidiaNimClient _nim;

        public ProgressCoachAgent(NvidiaNimClient nim) => _nim = nim;

        public Task<string> RunAsync(ProgressContext context, CancellationToken cancellationToken = default)
        {
            var prompt = $"""
            Student: {context.StudentName}
            Course: {context.CourseTitle}
            Progress: {context.ProgressPercent}%
            Completed lessons: {string.Join(", ", context.CompletedLessons)}
            Last lesson: {context.LastLessonTitle}
            Quiz performance: {context.QuizPerformance}

            Return JSON with nextLessonAdvice, catchUpPlan, risks, and encouragement.
            Keep it specific to the known progress data.
            """;
            return _nim.GenerateAsync("You are a progress coach that recommends the next concrete study action from actual progress data.", prompt, cancellationToken);
        }
    }
}
