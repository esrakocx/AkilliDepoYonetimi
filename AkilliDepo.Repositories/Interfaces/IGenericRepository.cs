using AkilliDepo.Entities.Models;

namespace AkilliDepo.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id, string companyId);
        Task<List<T>> GetAllByCompanyAsync(string companyId);
        Task<T> CreateAsync(T entity);
        Task UpdateAsync(T entity);
        Task SoftDeleteAsync(T entity);
    }
}
