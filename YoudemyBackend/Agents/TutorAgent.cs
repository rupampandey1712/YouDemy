namespace YoudemyBackend.Agents
{
    public class TutorAgent : IAgent<LessonContext>
    {
        private readonly NvidiaNimClient _nim;

        public TutorAgent(NvidiaNimClient nim) => _nim = nim;

        public Task<string> RunAsync(LessonContext context, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(context.Description) && string.IsNullOrWhiteSpace(context.Summary))
            {
                return Task.FromResult("""{"answer":"I need more course material for this lesson before I can answer reliably.","nextSteps":["Add a lesson description, transcript, notes, or summary."]}""");
            }

            var prompt = $"""
            Course: {context.CourseTitle}
            Lesson: {context.LessonTitle}
            Description: {context.Description}
            Existing summary: {context.Summary}
            Student notes: {context.StudentNotes}
            Student question: {context.Question}

            Answer using only the provided course context. If the context is insufficient, say exactly what is missing.
            Return JSON with answer, evidence, and nextSteps.
            """;
            return _nim.GenerateAsync("You are Youdemy's lesson tutor. Be concise, practical, and do not hallucinate.", prompt, cancellationToken);
        }
    }
}
