using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IOrderService
{
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task<int> CreateAsync(Order order);
    Task<int> UpdateAsync(int id, Order order);
    Task<int> DeleteAsync(int id);

}
