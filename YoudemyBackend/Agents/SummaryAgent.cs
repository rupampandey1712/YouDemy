namespace YoudemyBackend.Agents
{
    public class SummaryAgent : IAgent<LessonContext>
    {
        private readonly NvidiaNimClient _nim;

        public SummaryAgent(NvidiaNimClient nim) => _nim = nim;

        public Task<string> RunAsync(LessonContext context, CancellationToken cancellationToken = default)
        {
            var prompt = $"""
            Create {context.Format ?? "beginner-friendly"} study material.
            Course: {context.CourseTitle}
            Lesson: {context.LessonTitle}
            Description: {context.Description}
            Existing notes: {context.StudentNotes}

            Return JSON with conciseSummary, detailedNotes, keyTakeaways, and flashcards.
            Do not introduce facts beyond the context.
            """;
            return _nim.GenerateAsync("You create accurate lesson summaries and flashcards from supplied course context only.", prompt, cancellationToken);
        }
    }
}
