using System.Linq.Expressions;

namespace StudyRooms.Application.Abstractions.Generic;

public interface IRepository<T> where T : class
{
    Task<T?> GetAsync(Expression<Func<T, bool>> expression, params string[] includes);
    Task<T?> GetAsync(Expression<Func<T, bool>> expression);
    Task<IQueryable<T>> GetAllAsync(Expression<Func<T, bool>>? expression = null, params string[] includes);
    Task<IQueryable<T>> GetAllAsync(Expression<Func<T, bool>>? expression = null);
    Task<bool> IsExistAsync(Expression<Func<T, bool>> expression);
    Task AddAsync(T entity);
    void Remove(T entity);
    void Update(T entity);
    Task<int> SaveChangesAsync();
}
