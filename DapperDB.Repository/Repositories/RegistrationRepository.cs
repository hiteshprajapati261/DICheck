using Dapper;
using DapperDB.Domain.Entity;
using DapperDB.Domain.Models;
using DapperDB.Repository.Interfaces;
using System.Data;
using static Dapper.SqlMapper;

namespace DapperDB.Repository.Repositories
{
    public class RegistrationRepository : IRegistrationRepository
    {
        private readonly DbConnectionFactory _dbConnectionFactory;

        public RegistrationRepository(DbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task<ResponseModel> AddAsync(Registration entity)
        {
            try
            {
                using var conn = _dbConnectionFactory.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@Id", entity.Id, DbType.Int32, ParameterDirection.InputOutput);
                parameters.Add("@EventId", entity.EventId);
                parameters.Add("@Name", entity.Name);
                parameters.Add("@TotalSeats", entity.TotalSeat);                
                int affectedRows = await conn.ExecuteAsync("spInsertRegistration", parameters, commandType: CommandType.StoredProcedure);
                if (affectedRows > 0)
                {
                    var newId = parameters.Get<int>("@Id");
                    return new ResponseModel { Success = true, StatusCode = 201, Message = "Registration created successfully", Data = newId };
                }
                else
                {
                    return new ResponseModel { Success = false, StatusCode = 500, Message = "Registration not created successfully" };
                }
            }
            catch (Exception ex)
            {
                return new ResponseModel { Success = false, StatusCode = 500, Message = $"Error occurred while creating Registration: {ex.Message}" };
            }
        }
    }
}
