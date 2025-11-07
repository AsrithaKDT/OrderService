using CodeFirstApp.Models;

namespace CodeFirstApp.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);

        Task<Order> CreateAsync(Order order);

        Task<bool> UpdateAsync(int id, Order order);

        Task<bool> DeleteAsync(int id);
    }
}
