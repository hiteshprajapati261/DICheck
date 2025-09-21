using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;
using PractilePreparation.Repositoy.Interfaces;
using PractilePreparation.Services.Interfaces;

namespace PractilePreparation.Services.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository userRepository)
        {
            _orderRepository = userRepository;
        }      
        
        //public async Task<ResponseModel> CreateUser(User user)
        //{
        //    return await _userRepository.Add(user);
        //}

        public Task<ResponseModel> SaveOrderWithDetailsAsync(Order order)
        {
            /*
             * using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Save Parent
            var orderId = await _orderRepository.AddOrderAsync(order);

            // Attach FK in children
            foreach (var detail in order.OrderDetails)
                detail.OrderId = orderId;

            // Save Children
            await _orderRepository.AddOrderDetailsAsync(order.OrderDetails);

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
             */
            throw new NotImplementedException();
        }
    }
}