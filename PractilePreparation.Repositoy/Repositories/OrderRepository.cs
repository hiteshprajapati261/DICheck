using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;
using PractilePreparation.Repositoy.Interfaces;
using System.Net.Sockets;

namespace PractilePreparation.Repositoy.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly PractilePreparationDbContext _context;

        public OrderRepository(PractilePreparationDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseModel> AddOrder(Order order)
        {
            _context.Orders.Add(order);
            var result = await _context.SaveChangesAsync();
            if (result > 0)
            {
                return new ResponseModel
                {
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Order created successfully.",
                    Data = result
                };
            }
            return new ResponseModel { Success = false, StatusCode = StatusCodes.Status500InternalServerError, Message = "Order does not created." };
        }

        public async Task<ResponseModel> AddOrderDetails(List<OrderDetail> orderDetails)
        {
            _context.OrderDetails.AddRange(orderDetails);
            var result =  await _context.SaveChangesAsync();

            if (result > 0)
            {
                return new ResponseModel
                {
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Order details created successfully.",
                    Data = orderDetails
                };
            }
            return new ResponseModel { Success = false, StatusCode = StatusCodes.Status500InternalServerError, Message = "Order  detail does not created." };
        }
    }
}
