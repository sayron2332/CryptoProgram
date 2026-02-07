using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using CryptoProgram.Core.Interfaces;
using CryptoProgram.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;


namespace CryptoProgram.Infrastructure.Repository
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class, IEntity
    {
        private readonly AppDbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<TEntity?> GetById(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public IQueryable<TEntity> ApplySpecification(ISpecification<TEntity> specification)
        {
            return SpecificationEvaluator.Default.GetQuery(_dbSet.AsQueryable(), specification);
        }

        public async Task<TEntity?> GetItemBySpec(ISpecification<TEntity> specification)
        {
            return await ApplySpecification(specification).FirstOrDefaultAsync();
        }

        public async Task Insert(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public Task Update(TEntity entity)
        {
            var entry = _context.Entry(entity);
            if (entry.State == EntityState.Detached)
                _dbSet.Attach(entity);
            entry.State = EntityState.Modified;
            return Task.CompletedTask;
        }

        public Task Delete(TEntity entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
                _dbSet.Attach(entity);
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task Delete(object id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
                await Delete(entity);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
