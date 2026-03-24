using System;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class OrderService(DataContext context) : IOrderService
{
    public async Task<int> CreateAsync(Order order)
    {
        await context.Orders.AddAsync(order);
        return await context.SaveChangesAsync();
    }

    public async Task<int> DeleteAsync(int id)
    {
        var entity = await context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (entity is null)
        {
            return 0;
        }

        context.Orders.Remove(entity);
        return await context.SaveChangesAsync();
    }

    public async Task<List<Order>> GetAllAsync()
    {
        return await context.Orders.ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await context.Orders.FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<int> UpdateAsync(int id, Order order)
    {
        var entity = await context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (entity is null)
        {
            return 0;
        }

        entity.CreatedAt = order.CreatedAt;
        entity.UpdatedAt = order.UpdatedAt;
        entity.Status = order.Status;

        return await context.SaveChangesAsync();
    }
}
