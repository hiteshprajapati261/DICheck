using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;
using PractilePreparation.Repositoy.Interfaces;
using System.Net.Sockets;

namespace PractilePreparation.Repositoy.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly PractilePreparationDbContext _context;

        public UserRepository(PractilePreparationDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseModel> AuthenticateUser(LoginModel model)
        {
            var result = await _context.Users.SingleOrDefaultAsync(u => u.Name == model.Username && u.Email == model.Password);
            if (result != null)
            {
                return new ResponseModel { Success = true, StatusCode = StatusCodes.Status200OK, Data = result };
            }
            else
            {
                return new ResponseModel { Success = false, StatusCode = StatusCodes.Status404NotFound, Message = "User does not found." };
            }
        }

        public async Task<ResponseModel> Add(User entity)
        {
            await _context.Users.AddAsync(entity);
            var result = await _context.SaveChangesAsync();
            if (result > 0)
            {
                return new ResponseModel
                {
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "User created successfully.",
                    Data = entity
                };
            }
            return new ResponseModel { Success = false, StatusCode = StatusCodes.Status500InternalServerError, Message = "User does not created." };
        }

        public async Task<ResponseModel> Delete(int id)
        {
            var entityResult = await GetById(id);
            if (!entityResult.Success)
            {
                return entityResult;
            }
            var user = entityResult.Data as User;
            _context.Users.Remove(user);
            var result = await _context.SaveChangesAsync();

            if (result > 0)
            {
                return new ResponseModel
                {
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "User deleted successfully.",
                    Data = user
                };
            }
            return new ResponseModel { Success = false, StatusCode = StatusCodes.Status500InternalServerError, Message = "User does not deleted." };

        }

        public async Task<List<UserModel>> GetAll(string searchText)
        {
            return await (from u in _context.Users
                          join d in _context.Departments on u.DepartmentId equals d.Id
                          where (string.IsNullOrEmpty(searchText)
                          || u.Name.Contains(searchText)
                          || u.Email.Contains(searchText)
                          || u.Address.Contains(searchText)
                          || u.Mobile.Contains(searchText)
                          || d.Name.Contains(searchText))
                          select new UserModel
                          {
                              Id = u.Id,
                              Name = u.Name,
                              Email = u.Email,
                              Address = u.Address,
                              Mobile = u.Mobile,
                              DepartmentName = d.Name
                          }).ToListAsync();
        }

        public async Task<ResponseModel> GetById(int id)
        {
            var result = await _context.Users.SingleOrDefaultAsync(u => u.Id == id);
            if (result != null)
            {
                return new ResponseModel { Success = true, StatusCode = StatusCodes.Status200OK, Data = result };
            }
            else
            {
                return new ResponseModel { Success = false, StatusCode = StatusCodes.Status404NotFound, Message = "User does not exists." };
            }
        }

        public async Task<ResponseModel> Update(User user)
        {
            var entityResult = await GetById(user.Id);
            if (!entityResult.Success) { return entityResult; }

            var entity = entityResult.Data as User;
            entity.Name = user.Name;
            entity.Mobile = user.Mobile;
            entity.Email = user.Email;
            entity.Address = user.Address;
            entity.DepartmentId = user.DepartmentId;
            _context.Users.Update(entity);
            var result = await _context.SaveChangesAsync();

            if (result > 0)
            {
                return new ResponseModel
                {
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "User updated successfully.",
                    Data = entity
                };
            }
            return new ResponseModel { Success = false, StatusCode = StatusCodes.Status500InternalServerError, Message = "User does not updated." };
        }
    }
}
