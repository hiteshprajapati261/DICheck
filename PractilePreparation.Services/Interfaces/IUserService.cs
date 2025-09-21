using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;

namespace PractilePreparation.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserModel>> GetAllUsers(string searchText);
        Task<ResponseModel> GetUserById(int id);
        Task<ResponseModel> AuthenticateUser(LoginModel model);
        Task<ResponseModel> CreateUser(User user);
        Task<ResponseModel> UpdateUser(User user);
        Task<ResponseModel> DeleteUser(int id);
    }
}