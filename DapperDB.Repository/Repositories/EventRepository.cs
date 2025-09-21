using Dapper;
using DapperDB.Domain.Entity;
using DapperDB.Domain.Models;
using DapperDB.Repository.Interfaces;
using System.Data;
using static Dapper.SqlMapper;

namespace DapperDB.Repository.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly DbConnectionFactory _dbConnectionFactory;

        public EventRepository(DbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task<ResponseModel> GetAllAync(SearchFilterModel model)
        {
            try
            {
                using var conn = _dbConnectionFactory.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@PageNumber", model.PageNo);
                parameters.Add("@PageSize", model.PageSize);
                parameters.Add("@SortOrder", model.SortOrder);
                parameters.Add("@SortColumn", model.SortColumn);
                parameters.Add("@Search", model.SearchText);
                var events = await conn.QueryAsync<EventModel>("spGetEvents", parameters, commandType: CommandType.StoredProcedure);
                var eventList = events.ToList();
                //int totalCount = eventList.Any() ? eventList.First().TotalCount : 0;
                //return (eventList, totalCount);
                return new ResponseModel { Success = true, StatusCode = 500, Data = eventList };
            }
            catch (Exception ex)
            {
                return new ResponseModel { Success = false, StatusCode = 500, Message = $"Error occurred while fetching event: {ex.Message}" };
            }
        }

        public async Task<ResponseModel> AddAsync(Event entity)
        {
            try
            {
                using var conn = _dbConnectionFactory.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@Id", entity.Id, DbType.Int32, ParameterDirection.InputOutput);
                parameters.Add("@Title", entity.Title);
                parameters.Add("@Description", entity.Description);
                parameters.Add("@Venue", entity.Venue);
                parameters.Add("@StartDate", entity.StartDate);
                parameters.Add("@EndData", entity.EndData);
                parameters.Add("@Price", entity.Price);
                parameters.Add("@TotalCount", entity.TotalCount);
                parameters.Add("@CreatedDate", entity.CreatedDate);
                int affectedRows = await conn.ExecuteAsync("spInsertUpdateEvent", parameters, commandType: CommandType.StoredProcedure);
                if (affectedRows > 0)
                {
                    var newId = parameters.Get<int>("@Id");
                    return new ResponseModel { Success = true, StatusCode = 201, Message = "Event created successfully", Data = newId };
                }
                else
                {
                    return new ResponseModel { Success = false, StatusCode = 500, Message = "Event not created successfully" };
                }
            }
            catch (Exception ex)
            {
                return new ResponseModel { Success = false, StatusCode = 500, Message = $"Error occurred while creating event: {ex.Message}" };
            }
        }

        public async Task<ResponseModel> UpdateAsync(Event updatedEntity)
        {
            try
            {
                using var conn = _dbConnectionFactory.CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@Id", updatedEntity.Id, DbType.Int32, ParameterDirection.InputOutput);
                parameters.Add("@Title", updatedEntity.Title);
                parameters.Add("@Description", updatedEntity.Description);
                parameters.Add("@Venue", updatedEntity.Venue);
                parameters.Add("@StartDate", updatedEntity.StartDate);
                parameters.Add("@EndData", updatedEntity.EndData);
                parameters.Add("@Price", updatedEntity.Price);
                parameters.Add("@TotalCount", updatedEntity.TotalCount);
                parameters.Add("@CreatedDate", updatedEntity.CreatedDate);
                int affectedRows = await conn.ExecuteAsync("spInsertUpdateEvent", parameters, commandType: CommandType.StoredProcedure);
                if (affectedRows > 0)
                {
                    var newId = parameters.Get<int>("@Id");
                    return new ResponseModel { Success = true, StatusCode = 201, Message = "Event updated successfully", Data = newId };
                }
                else
                {
                    return new ResponseModel { Success = false, StatusCode = 500, Message = "Event not updated successfully" };
                }
            }
            catch (Exception ex)
            {
                return new ResponseModel { Success = false, StatusCode = 500, Message = $"Error occurred while creating event: {ex.Message}" };
            }
        }
    }
}
