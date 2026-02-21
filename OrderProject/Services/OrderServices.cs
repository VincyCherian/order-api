
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using OrderProject.Data;
using OrderProject.Models;
using System.ComponentModel;
using System.Numerics;
using OrderProject.Enums;


namespace OrderProject.Services
{
    public class OrderServices : IOrderServices
    {
        private readonly AppDbContext _context;
        public OrderServices(AppDbContext context) {
            _context = context;
        }

        public async Task<Order> CreateOrder(Order o)
        {
            o.Status = OrderStatus.Pending;
            var ord = await _context.Orders.AddAsync(o);
            await _context.SaveChangesAsync();
            return o;
        }
        public async Task<ResultStatus> UpdateOrder(int id, Order o)
        {
            var OldOrder = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id);

            if (OldOrder != null)
            {
                if (OldOrder.Status.Equals(OrderStatus.Completed))
                    return ResultStatus.OrderAlreadyCompleted;  // Client tried to update completed order
                
                OldOrder.TotalAmount = o.TotalAmount;
                OldOrder.CustomerName = o.CustomerName;
                OldOrder.OrderDate = o.OrderDate;

                await _context.SaveChangesAsync();
                return ResultStatus.Success; 
            }

            else
                return ResultStatus.NotFound; 
        }

        public async Task<Order?> GetOrderById(int id)
        {
            return  await _context.Orders.FirstOrDefaultAsync(ord => ord.OrderId == id);

        }
        public async Task<List<Order>> GetAllOrder()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<ResultStatus> DeleteOrder(int id)
        {
            var ord = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id);

            if(ord != null)
            {
                if (ord.Status != OrderStatus.Completed)
                {
                    _context.Orders.Remove(ord);
                    await _context.SaveChangesAsync();
                    return ResultStatus.Success; 
                }
                else
                    return ResultStatus.OrderAlreadyCompleted; // Completed Order cannot be deleted.
            }
            else
                return ResultStatus.NotFound; 
        }


        public async Task<ResultStatus> CompleteOrder(int id)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(ord => ord.OrderId == id);

            if (order == null)
            {
                return ResultStatus.NotFound;
            }

            if (order.Status == OrderStatus.Completed)
            {
                return ResultStatus.OrderAlreadyCompleted;
            }

            if(order.Status == OrderStatus.Cancelled)
            {
                return ResultStatus.CancelledOrder;
            }

            order.Status = OrderStatus.Completed;
            await _context.SaveChangesAsync();
            return ResultStatus.Success;

        }


        public async Task<ResultStatus> CancelOrder(int id)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(ord => ord.OrderId == id);

            if (order == null)
                return ResultStatus.NotFound;
            
            if (order.Status == OrderStatus.Completed)
                return ResultStatus.OrderAlreadyCompleted;

            if (order.Status == OrderStatus.Cancelled)
                return ResultStatus.CancelledOrder;

            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();
            return ResultStatus.Success;
        }

    }
}
