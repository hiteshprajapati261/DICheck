using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;

namespace PractilePreparation.Services.Interfaces
{
    public interface IOrderService
    {
        Task<ResponseModel> SaveOrderWithDetailsAsync(Order order);
    }
}