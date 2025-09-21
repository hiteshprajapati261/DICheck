using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;

namespace PractilePreparation.Repositoy.Interfaces
{
    public interface IUserRepository
    {
        Task<List<UserModel>> GetAll(string searchText);
        Task<ResponseModel> GetById(int id);
        Task<ResponseModel> AuthenticateUser(LoginModel model);
        Task<ResponseModel> Add(User user);
        Task<ResponseModel> Update(User user);
        Task<ResponseModel> Delete(int id);
    }
}