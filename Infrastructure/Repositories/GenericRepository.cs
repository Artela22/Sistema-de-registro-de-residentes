using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Core.Interfaces;
using Infrastructure.Data;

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

		public async Task<T> GetByIdAsync(object id)
		{
			// Funciona con cualquier tipo de PK (int, string, Guid)
			return await _dbSet.FindAsync(id);
		}

		public async Task AddAsync(T entity)
		{
			await _dbSet.AddAsync(entity);
		}

		public void Update(T entity)
		{
			_dbSet.Update(entity);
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

