using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Core.Interfaces;
using Infrastructure.Data;
using System.Linq;

namespace Infrastructure.Repositories
{
	/// <summary>
	/// Implementación genérica de CRUD basada en Entity Framework Core.
	/// </summary>
	public class GenericRepository<T> : IRepository<T> where T : class
	{
		protected readonly AppDbContext _context;
		protected readonly DbSet<T> _dbSet;

		public GenericRepository(AppDbContext context)
		{
			_context = context;
			_dbSet = _context.Set<T>();
		}

		public async Task<IEnumerable<T>> GetAllAsync()
		{
			// Sin tracking para lecturas más rápidas
			return await _dbSet.AsNoTracking().ToListAsync();
		}

        public virtual async Task<T> GetByIdAsync(object id)
        {
            var e = await _dbSet.FindAsync(id);
            return e ?? throw new InvalidOperationException(
                $"No se encontró {typeof(T).Name} con Id '{id}'.");
        }


        public async Task AddAsync(T entity)
		{
			await _dbSet.AddAsync(entity);
		}

        public void Update(T entity)
        {
            // Detach de cualquier instancia local con la misma PK para evitar
            // "The instance of entity type ... cannot be tracked because another instance with the same key value is already being tracked."
            var entry = _context.Entry(entity);
            var key = entry.Metadata.FindPrimaryKey();

            if (key != null)
            {
                var local = _dbSet.Local.FirstOrDefault(e =>
                {
                    var localEntry = _context.Entry(e);
                    foreach (var p in key.Properties)
                    {
                        var localVal = localEntry.Property(p.Name).CurrentValue;
                        var newVal = entry.Property(p.Name).CurrentValue;
                        if (!Equals(localVal, newVal)) return false;
                    }
                    return true;
                });

                if (local != null)
                {
                    _context.Entry(local).State = EntityState.Detached;
                }
            }

            // Adjunta la entidad entrante y márcala como modificada
            _dbSet.Attach(entity);
            entry.State = EntityState.Modified;
        }


        public void Delete(T entity)
		{
			_dbSet.Remove(entity);
		}

		public async Task<int> SaveChangesAsync()
		{
			return await _context.SaveChangesAsync();
		}
	}
}

