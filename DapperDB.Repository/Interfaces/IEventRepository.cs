using DapperDB.Domain.Entity;
using DapperDB.Domain.Models;

namespace DapperDB.Repository.Interfaces
{
    public interface IEventRepository
    {
        Task<ResponseModel> GetAllAync(SearchFilterModel model);

        Task<ResponseModel> AddAsync(Event entity);

        Task<ResponseModel> UpdateAsync(Event updatedEntity);
    }
}