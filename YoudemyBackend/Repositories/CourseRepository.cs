using Microsoft.EntityFrameworkCore;
using YoudemyBackend.Data;
using YoudemyBackend.Models;

namespace YoudemyBackend.Repositories
{
    public class CourseRepository : EfRepository<Course>, ICourseRepository
    {
        public CourseRepository(ApplicationDbContext db) : base(db) { }

        public IQueryable<Course> QueryWithGraph(bool includeDeleted = false)
        {
            var query = includeDeleted ? Db.Courses.IgnoreQueryFilters() : Db.Courses.AsQueryable();
            return query
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .Include(c => c.Tags)
                .Include(c => c.Sections.OrderBy(s => s.Order))
                    .ThenInclude(s => s.Lessons.OrderBy(l => l.Order));
        }

        public Task<Course?> GetBySlugWithGraphAsync(string slug, CancellationToken cancellationToken = default) =>
            QueryWithGraph().FirstOrDefaultAsync(c => c.Slug == slug, cancellationToken);

        public Task<Course?> GetByIdWithGraphAsync(Guid id, CancellationToken cancellationToken = default) =>
            QueryWithGraph().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }
}
