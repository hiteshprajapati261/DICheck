using DapperDB.Domain.Entity;
using DapperDB.Domain.Models;

namespace DapperDB.Repository.Interfaces
{
    public interface IRegistrationRepository
    {
        Task<ResponseModel> AddAsync(Registration entity);
    }
}