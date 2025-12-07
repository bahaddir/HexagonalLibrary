using HexagonalLibrary.Domain.Entities;
using System.Linq.Expressions;

namespace HexagonalLibrary.Domain.SecondaryPorts
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        IQueryable<T> Where(Expression<Func<T, bool>> exp);
        Task<bool> AnyAsync(Expression<Func<T, bool>> exp);

        Task CreateAsync(T entity);
        void Update(T entity);
        void Delete(T entity);


    }

}