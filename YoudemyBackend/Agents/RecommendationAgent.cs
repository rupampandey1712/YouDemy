namespace YoudemyBackend.Agents
{
    public class RecommendationAgent : IAgent<CourseCatalogContext>
    {
        private readonly NvidiaNimClient _nim;

        public RecommendationAgent(NvidiaNimClient nim) => _nim = nim;

        public Task<string> RunAsync(CourseCatalogContext context, CancellationToken cancellationToken = default)
        {
            var prompt = $"""
            Student goal: {context.Goal}
            Skill level: {context.SkillLevel}
            Interests: {string.Join(", ", context.Interests ?? Array.Empty<string>())}
            Available courses JSON: {context.CourseCatalogJson}

            Recommend only courses from the available catalog. Ask one follow-up question if the goal is unclear.
            Return JSON with recommendations, rationale, and followUpQuestion.
            """;
            return _nim.GenerateAsync("You are a course discovery agent for Youdemy.", prompt, cancellationToken);
        }
    }
}
