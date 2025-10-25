using Library.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Library.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly Data.AppDbContext _ctx;
    private readonly DbSet<T> _set;

    public GenericRepository(Data.AppDbContext ctx)
    {
        _ctx = ctx;
        _set = _ctx.Set<T>();
    }

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public void Delete(T entity) => _set.Remove(entity);
    public async Task<IReadOnlyList<T>> GetAllAsync() => await _set.ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
    public void Update(T entity) => _set.Update(entity);
    public async Task<bool> SaveChangesAsync() => await _ctx.SaveChangesAsync() > 0;
    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _set.Where(predicate).ToListAsync();
}
