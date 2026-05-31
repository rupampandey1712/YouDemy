using Microsoft.EntityFrameworkCore;
using YoudemyBackend.Models;

namespace YoudemyBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Section> Sections => Set<Section>();
        public DbSet<Lesson> Lessons => Set<Lesson>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<CompletedLesson> CompletedLessons => Set<CompletedLesson>();
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<CourseTag> CourseTags => Set<CourseTag>();
        public DbSet<LessonResource> LessonResources => Set<LessonResource>();
        public DbSet<Quiz> Quizzes => Set<Quiz>();
        public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
        public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
        public DbSet<QuizAttemptAnswer> QuizAttemptAnswers => Set<QuizAttemptAnswer>();
        public DbSet<AiConversation> AiConversations => Set<AiConversation>();
        public DbSet<AiMessage> AiMessages => Set<AiMessage>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(b =>
            {
                b.HasIndex(u => u.Email).IsUnique();
                b.Property(u => u.Role).HasConversion<string>();
            });

            modelBuilder.Entity<Course>(b =>
            {
                b.HasIndex(c => c.Slug).IsUnique();
                b.HasIndex(c => c.Status);
                b.HasIndex(c => c.CategoryId);
                b.HasQueryFilter(c => !c.IsDeleted);
                b.Property(c => c.Status).HasConversion<string>();
                b.Property(c => c.PriceType).HasConversion<string>();
                b.Property(c => c.Level).HasConversion<string>();
                b.HasOne(c => c.Instructor)
                    .WithMany(u => u.CoursesTaught)
                    .HasForeignKey(c => c.InstructorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Lesson>(b =>
            {
                b.HasIndex(l => l.YouTubeVideoId);
                b.HasQueryFilter(l => !l.IsDeleted);
            });

            modelBuilder.Entity<Section>(b =>
            {
                b.HasIndex(s => new { s.CourseId, s.Order });
            });

            modelBuilder.Entity<Category>(b =>
            {
                b.HasIndex(c => c.Slug).IsUnique();
            });

            modelBuilder.Entity<Enrollment>(b =>
            {
                b.HasIndex(e => new { e.UserId, e.CourseId }).IsUnique();
                b.HasOne(e => e.LastLesson)
                    .WithMany()
                    .HasForeignKey(e => e.LastLessonId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<CompletedLesson>(b =>
            {
                b.HasIndex(c => new { c.UserId, c.LessonId }).IsUnique();
            });

            modelBuilder.Entity<Note>(b =>
            {
                b.HasIndex(n => new { n.UserId, n.LessonId });
            });

            modelBuilder.Entity<LessonResource>(b =>
            {
                b.Property(r => r.Type).HasConversion<string>();
            });

            modelBuilder.Entity<QuizQuestion>(b =>
            {
                b.Property(q => q.QuestionType).HasConversion<string>();
            });

            modelBuilder.Entity<AiMessage>(b =>
            {
                b.Property(m => m.Role).HasConversion<string>();
            });

            // Relations
            modelBuilder.Entity<Course>()
                .HasMany(c => c.Sections)
                .WithOne(s => s.Course)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Section>()
                .HasMany(s => s.Lessons)
                .WithOne(l => l.Section)
                .HasForeignKey(l => l.SectionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.Course)
                .WithMany()
                .HasForeignKey(l => l.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CompletedLesson>()
                .HasOne(c => c.Course)
                .WithMany()
                .HasForeignKey(c => c.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CompletedLesson>()
                .HasOne(c => c.Lesson)
                .WithMany()
                .HasForeignKey(c => c.LessonId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Note>()
                .HasOne(n => n.Course)
                .WithMany()
                .HasForeignKey(n => n.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Note>()
                .HasOne(n => n.Lesson)
                .WithMany()
                .HasForeignKey(n => n.LessonId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Quiz>()
                .HasOne(q => q.Course)
                .WithMany()
                .HasForeignKey(q => q.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Quiz>()
                .HasOne(q => q.Lesson)
                .WithMany(l => l.Quizzes)
                .HasForeignKey(q => q.LessonId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Quiz>()
                .HasMany(q => q.Questions)
                .WithOne(q => q.Quiz)
                .HasForeignKey(q => q.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AiConversation>()
                .HasMany(c => c.Messages)
                .WithOne(m => m.Conversation)
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuizAttemptAnswer>()
                .HasOne(a => a.Question)
                .WithMany()
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AiConversation>()
                .HasOne(c => c.Course)
                .WithMany()
                .HasForeignKey(c => c.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AiConversation>()
                .HasOne(c => c.Lesson)
                .WithMany()
                .HasForeignKey(c => c.LessonId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Course)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            // Matching query filters for entities with required relationships to filtered entities
            modelBuilder.Entity<Section>().HasQueryFilter(s => s.Course == null || !s.Course.IsDeleted);
            modelBuilder.Entity<Enrollment>().HasQueryFilter(e => e.Course == null || !e.Course.IsDeleted);
            modelBuilder.Entity<CompletedLesson>().HasQueryFilter(cl => cl.Course == null || !cl.Course.IsDeleted);
            modelBuilder.Entity<CourseTag>().HasQueryFilter(ct => ct.Course == null || !ct.Course.IsDeleted);
            modelBuilder.Entity<LessonResource>().HasQueryFilter(lr => lr.Lesson == null || !lr.Lesson.IsDeleted);
            modelBuilder.Entity<Note>().HasQueryFilter(n => n.Course == null || !n.Course.IsDeleted);
            modelBuilder.Entity<Quiz>().HasQueryFilter(q => q.Course == null || !q.Course.IsDeleted);
            modelBuilder.Entity<Review>().HasQueryFilter(r => r.Course == null || !r.Course.IsDeleted);
        }

        public static void SeedSampleData(ApplicationDbContext db)
        {
            if (db.Users.Any()) return;

            var admin = new User { Id = Guid.NewGuid(), Name = "Admin", Email = "admin@youdemy.local", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"), Role = Role.Admin };
            var instructor = new User { Id = Guid.NewGuid(), Name = "Instructor", Email = "instructor@youdemy.local", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"), Role = Role.Instructor };
            var student = new User { Id = Guid.NewGuid(), Name = "Student", Email = "student@youdemy.local", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"), Role = Role.Student };

            db.Users.AddRange(admin, instructor, student);

            var development = new Category { Id = Guid.NewGuid(), Name = "Development", Slug = "development", Description = "Programming, software engineering, and cloud skills" };
            var data = new Category { Id = Guid.NewGuid(), Name = "Data Science", Slug = "data-science", Description = "Analytics, AI, and practical data workflows" };
            var design = new Category { Id = Guid.NewGuid(), Name = "Design", Slug = "design", Description = "UX, product design, and creative software" };
            db.Categories.AddRange(development, data, design);

            var course = new Course
            {
                Id = Guid.NewGuid(),
                Title = "Python for Data Science Foundations",
                Slug = "python-for-data-science-foundations",
                ShortDescription = "A practical YouTube-powered path into Python, notebooks, and data analysis.",
                Description = "Learn the foundations of Python for data science with curated YouTube lessons, guided summaries, notes, quizzes, and AI tutor support.",
                InstructorId = instructor.Id,
                CategoryId = data.Id,
                Status = CourseStatus.Published,
                ThumbnailUrl = "https://i.ytimg.com/vi/rfscVS0vtbw/hqdefault.jpg",
                Level = Level.Beginner,
                Language = "English",
                RatingAverage = 4.7,
                RatingCount = 126,
                EnrolledCount = 428
            };
            db.Courses.Add(course);
            db.CourseTags.AddRange(
                new CourseTag { Id = Guid.NewGuid(), CourseId = course.Id, Tag = "python" },
                new CourseTag { Id = Guid.NewGuid(), CourseId = course.Id, Tag = "data-science" },
                new CourseTag { Id = Guid.NewGuid(), CourseId = course.Id, Tag = "beginner" });

            var section = new Section { Id = Guid.NewGuid(), CourseId = course.Id, Title = "Getting Started", Order = 1 };
            db.Sections.Add(section);

            var lesson = new Lesson
            {
                Id = Guid.NewGuid(),
                CourseId = course.Id,
                SectionId = section.Id,
                Title = "Python in One Video",
                Description = "Set up the core mental model for Python syntax, variables, functions, and control flow.",
                YouTubeUrl = "https://www.youtube.com/watch?v=rfscVS0vtbw",
                YouTubeVideoId = "rfscVS0vtbw",
                YouTubeThumbnailUrl = "https://i.ytimg.com/vi/rfscVS0vtbw/hqdefault.jpg",
                DurationSeconds = 15840,
                Order = 1,
                AiSummary = "Python is a readable general-purpose programming language. Focus first on variables, data types, conditionals, loops, functions, and working in small runnable examples."
            };
            db.Lessons.Add(lesson);

            db.SaveChanges();
        }
    }
}
