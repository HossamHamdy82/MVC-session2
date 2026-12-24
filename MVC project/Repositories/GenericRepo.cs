using Microsoft.EntityFrameworkCore;
using MVC_project.Abstractions;
using MVC_project.Entities;
using System.Linq.Expressions;

namespace MVC_project.Repositories
{
    public class GenericRepo<T> : IGenericRepo<T> where T : BaseEntity
    {
        private readonly AppDBContext _context;

        public GenericRepo(AppDBContext context)
        {
            _context = context;
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Set<T>().AnyAsync(predicate, ct);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate, CancellationToken ct = default)
        {
            if(predicate != null)
                return await _context.Set<T>().CountAsync(predicate, ct);

            return await _context.Set<T>().CountAsync(ct);
        }

        public async Task<int> CreateTAsync(T Entity, CancellationToken ct = default)
        {
            _context.Set<T>().Add(Entity);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteTAsync(T Entity, CancellationToken ct = default)
        {
            _context.Set<T>().Remove(Entity);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<T>> GetAllTsAsync(Expression<Func<T, bool>> ? predicate, CancellationToken ct = default)
        {
            var query = _context.Set<T>().AsNoTracking();
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.ToListAsync(ct);
        }
        public async Task<T?> GetTByIdAsync(int id, bool isTracked, CancellationToken ct = default)
        {
            if (isTracked)
            {
                return await _context.Set<T>().FirstOrDefaultAsync(m => m.Id == id, ct);
            }
            else
            {
                return await _context.Set<T>().AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct);
            }
        }

        public Task<int> SaveUpdatesTAsync(CancellationToken ct = default)
        {
            return _context.SaveChangesAsync(ct);
        }
    }
}
