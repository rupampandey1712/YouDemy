namespace YoudemyBackend.Agents
{
    public class LearningPathAgent : IAgent<CourseCatalogContext>
    {
        private readonly NvidiaNimClient _nim;

        public LearningPathAgent(NvidiaNimClient nim) => _nim = nim;

        public Task<string> RunAsync(CourseCatalogContext context, CancellationToken cancellationToken = default)
        {
            var prompt = $"""
            Goal: {context.Goal}
            Skill level: {context.SkillLevel}
            Available courses JSON: {context.CourseCatalogJson}

            Build an ordered roadmap using available courses where useful. Return JSON with milestones, estimatedDifficulty, recommendedCourseIds, weeklyPlan, and missingPrerequisites.
            """;
            return _nim.GenerateAsync("You build practical learning paths from a user's goal and the available Youdemy course catalog.", prompt, cancellationToken);
        }
    }
}
