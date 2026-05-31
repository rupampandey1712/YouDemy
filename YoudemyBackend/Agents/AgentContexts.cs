namespace YoudemyBackend.Agents
{
    public record LessonContext(
        string CourseTitle,
        string LessonTitle,
        string? Description,
        string? Summary,
        string? StudentNotes,
        string? Question,
        string? Format = null);

    public record CourseCatalogContext(
        string Goal,
        string? SkillLevel,
        string CourseCatalogJson,
        IReadOnlyList<string>? Interests = null);

    public record ProgressContext(
        string StudentName,
        string CourseTitle,
        double ProgressPercent,
        IReadOnlyList<string> CompletedLessons,
        string? LastLessonTitle,
        string? QuizPerformance);
}
