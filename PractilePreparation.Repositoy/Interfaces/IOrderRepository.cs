using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;

namespace PractilePreparation.Repositoy.Interfaces
{
    public interface IOrderRepository
    {
        Task<ResponseModel> AddOrder(Order order);
        Task<ResponseModel> AddOrderDetails(List<OrderDetail> orderDetails);
    }
}