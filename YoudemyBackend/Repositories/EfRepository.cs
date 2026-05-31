using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using YoudemyBackend.Data;

namespace YoudemyBackend.Repositories
{
    public class EfRepository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext Db;
        protected readonly DbSet<T> Set;

        public EfRepository(ApplicationDbContext db)
        {
            Db = db;
            Set = db.Set<T>();
        }

        public virtual IQueryable<T> Query() => Set.AsQueryable();

        public virtual Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Set.FindAsync([id], cancellationToken).AsTask();

        public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default) =>
            Query().FirstOrDefaultAsync(predicate, cancellationToken);

        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default) =>
            Query().AnyAsync(predicate, cancellationToken);

        public Task<List<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            var query = Query();
            if (predicate is not null) query = query.Where(predicate);
            return query.ToListAsync(cancellationToken);
        }

        public void Add(T entity) => Set.Add(entity);
        public void AddRange(IEnumerable<T> entities) => Set.AddRange(entities);
        public void Remove(T entity) => Set.Remove(entity);
        public void RemoveRange(IEnumerable<T> entities) => Set.RemoveRange(entities);
    }
}
