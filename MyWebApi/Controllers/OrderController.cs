using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController(IOrderService orderService) : ControllerBase
{

    [HttpGet]
    public IActionResult GetAll()
    {
        var orders = orderService.GetAllAsync().Result;
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var order = orderService.GetByIdAsync(id).Result;
        if (order is null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    [HttpPost]
    public IActionResult Create(Order order)
    {
        var result = orderService.CreateAsync(order).Result;
        if (result == 0)
        {
            return BadRequest();
        }

        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Order order)
    {
        var result = orderService.UpdateAsync(id, order).Result;
        if (result == 0)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) 
    {
        var result = orderService.DeleteAsync(id).Result;
        if (result == 0)
        {
            return NotFound();
        }

        return Ok();
    }
}
