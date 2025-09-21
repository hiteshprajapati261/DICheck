using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;
using PractilePreparation.Repositoy.Interfaces;
using PractilePreparation.Services.Interfaces;

namespace PractilePreparation.Services.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }      
        
        public async Task<ResponseModel> AuthenticateUser(LoginModel model)
        {
            return await _userRepository.AuthenticateUser(model);
        }

        public async Task<List<UserModel>> GetAllUsers(string searchText)
        {
            return await _userRepository.GetAll(searchText);
        }

        public async Task<ResponseModel> GetUserById(int id)
        {
            return await _userRepository.GetById(id);
        }

        public async Task<ResponseModel> CreateUser(User user)
        {
            return await _userRepository.Add(user);
        }

        public async Task<ResponseModel> UpdateUser(User user)
        {
            return await _userRepository.Update(user);
        }

        public async Task<ResponseModel> DeleteUser(int id)
        {
            return await _userRepository.Delete(id);
        }
    }
}