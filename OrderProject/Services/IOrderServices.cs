using Microsoft.EntityFrameworkCore;

using Microsoft.SqlServer ;
using OrderProject.Data;
using OrderProject.Enums;
using OrderProject.Models;


namespace OrderProject.Services
{
    public interface IOrderServices
    {
        public Task<Order> CreateOrder(Order o);

        public Task<ResultStatus> UpdateOrder(int id, Order o);

        public Task<Order?> GetOrderById(int id);

        public Task<List<Order>> GetAllOrder();

        public Task<ResultStatus> DeleteOrder(int id);

        public Task<ResultStatus> CompleteOrder(int id);

        public Task<ResultStatus> CancelOrder(int id);
    }
}
