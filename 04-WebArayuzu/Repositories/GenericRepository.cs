using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using _04_WebArayuzu.Models;

namespace _04_WebArayuzu.Repositories;

// ============================================================
//  TEK REPOSITORY: GenericRepository<T>
//  Hocanın CoreMVC-db-uygulama düzenindeki gibi:
//    - Ayrı proje/katman yok, sınıf aynı .NET projesinin içinde.
//    - Her tablo için ayrı repository sınıfı yok; tek generic sınıf
//      bütün varlıklarda kullanılır (Add/Update/Delete içinde SaveChanges).
// ============================================================

public class GenericRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public IQueryable<T> Where(Expression<Func<T, bool>> expression)
    {
        return _dbSet.Where(expression);
    }
}
