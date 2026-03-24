using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController(IProductService productService) : ControllerBase
{

    [HttpGet]
    public IActionResult GetAll()
    {
        var products = productService.GetAllAsync().Result;
        return Ok(products);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = productService.GetByIdAsync(id).Result;
        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        var result = productService.CreateAsync(product).Result;
        if (result == 0)
        {
            return BadRequest();
        }

        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Product product)
    {
        var result = productService.UpdateAsync(id, product).Result;
        if (result == 0)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) 
    {
        var result = productService.DeleteAsync(id).Result;
        if (result == 0)
        {
            return NotFound();
        }

        return Ok();
    }
}
