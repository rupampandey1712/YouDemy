using YoudemyBackend.Data;
using YoudemyBackend.Models;

namespace YoudemyBackend.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Users = new EfRepository<User>(db);
            Courses = new CourseRepository(db);
            Categories = new EfRepository<Category>(db);
            CourseTags = new EfRepository<CourseTag>(db);
            Sections = new EfRepository<Section>(db);
            Lessons = new EfRepository<Lesson>(db);
            LessonResources = new EfRepository<LessonResource>(db);
            Enrollments = new EfRepository<Enrollment>(db);
            CompletedLessons = new EfRepository<CompletedLesson>(db);
            Notes = new EfRepository<Note>(db);
            Quizzes = new EfRepository<Quiz>(db);
            QuizQuestions = new EfRepository<QuizQuestion>(db);
            QuizAttempts = new EfRepository<QuizAttempt>(db);
            QuizAttemptAnswers = new EfRepository<QuizAttemptAnswer>(db);
            AiConversations = new EfRepository<AiConversation>(db);
            AiMessages = new EfRepository<AiMessage>(db);
            Reviews = new EfRepository<Review>(db);
        }

        public IRepository<User> Users { get; }
        public ICourseRepository Courses { get; }
        public IRepository<Category> Categories { get; }
        public IRepository<CourseTag> CourseTags { get; }
        public IRepository<Section> Sections { get; }
        public IRepository<Lesson> Lessons { get; }
        public IRepository<LessonResource> LessonResources { get; }
        public IRepository<Enrollment> Enrollments { get; }
        public IRepository<CompletedLesson> CompletedLessons { get; }
        public IRepository<Note> Notes { get; }
        public IRepository<Quiz> Quizzes { get; }
        public IRepository<QuizQuestion> QuizQuestions { get; }
        public IRepository<QuizAttempt> QuizAttempts { get; }
        public IRepository<QuizAttemptAnswer> QuizAttemptAnswers { get; }
        public IRepository<AiConversation> AiConversations { get; }
        public IRepository<AiMessage> AiMessages { get; }
        public IRepository<Review> Reviews { get; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => _db.SaveChangesAsync(cancellationToken);
    }
}
