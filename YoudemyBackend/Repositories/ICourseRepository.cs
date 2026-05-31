using YoudemyBackend.Models;

namespace YoudemyBackend.Repositories
{
    public interface ICourseRepository : IRepository<Course>
    {
        IQueryable<Course> QueryWithGraph(bool includeDeleted = false);
        Task<Course?> GetBySlugWithGraphAsync(string slug, CancellationToken cancellationToken = default);
        Task<Course?> GetByIdWithGraphAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
