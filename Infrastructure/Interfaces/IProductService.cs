using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<int> CreateAsync(Product product);
    Task<int> UpdateAsync(int id, Product product);
    Task<int> DeleteAsync(int id);


}
