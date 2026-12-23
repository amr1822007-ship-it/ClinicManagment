using ClincManagment.Entites;
using ClincManagment.Repositores.interfaces;
using Microsoft.EntityFrameworkCore;
using ClincManagment.contexts;
using System.Linq.Expressions;
namespace ClincManagment.Repositores.classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly clinicDBcontext _dbcontext;
        protected readonly DbSet<TEntity> _Set;
        
        public GenericRepository(clinicDBcontext dbcontext)
        {
            _dbcontext = dbcontext;
            _Set = _dbcontext.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.AddAsync(entity);
            return await _dbcontext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await _Set.AnyAsync(expression, ct);
        }

        public async Task<int> DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _Set.FindAsync([id], ct);
            if (entity == null)
                throw new InvalidOperationException("Entity not found");

            _Set.Remove(entity);
            return await _dbcontext.SaveChangesAsync(ct);
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _Set.AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetById(int id, CancellationToken ct = default)
        {
            return await _Set.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Update(entity);
            return await _dbcontext.SaveChangesAsync(ct);
        }
    }
}
