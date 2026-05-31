using YoudemyBackend.Models;

namespace YoudemyBackend.Repositories
{
    public interface IUnitOfWork
    {
        IRepository<User> Users { get; }
        ICourseRepository Courses { get; }
        IRepository<Category> Categories { get; }
        IRepository<CourseTag> CourseTags { get; }
        IRepository<Section> Sections { get; }
        IRepository<Lesson> Lessons { get; }
        IRepository<LessonResource> LessonResources { get; }
        IRepository<Enrollment> Enrollments { get; }
        IRepository<CompletedLesson> CompletedLessons { get; }
        IRepository<Note> Notes { get; }
        IRepository<Quiz> Quizzes { get; }
        IRepository<QuizQuestion> QuizQuestions { get; }
        IRepository<QuizAttempt> QuizAttempts { get; }
        IRepository<QuizAttemptAnswer> QuizAttemptAnswers { get; }
        IRepository<AiConversation> AiConversations { get; }
        IRepository<AiMessage> AiMessages { get; }
        IRepository<Review> Reviews { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
