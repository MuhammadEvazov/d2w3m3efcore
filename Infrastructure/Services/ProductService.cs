using System;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class ProductService(DataContext context) : IProductService
{
    public async Task<int> CreateAsync(Product product)
    {
        await context.Products.AddAsync(product);
        return await context.SaveChangesAsync();
    }

    public async Task<int> DeleteAsync(int id)
    {
        var entity = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (entity is null)
        {
            return 0;
        }

        context.Products.Remove(entity);
        return await context.SaveChangesAsync();
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await context.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await context.Products.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<int> UpdateAsync(int id, Product product)
    {
        var entity = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (entity is null)
        {
            return 0;
        }

        entity.Name = product.Name;
        entity.Description = product.Description;
        entity.Price = product.Price;
        entity.Stock = product.Stock;

        return await context.SaveChangesAsync();
    }
}
