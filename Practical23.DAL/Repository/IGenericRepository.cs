namespace Practical23.DAL.Repository;

public interface IGenericRepository<T>
    where T : class
{
    Task<T> CreateAsync(T entity);

    Task<T?> GetByIdAsync(int id);

    Task<List<T>> GetAllAsync();

    Task UpdateAsync(T entity);
}