using Services.DTOs;
using Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IService<CustomerDTO> _service;

    public CustomersController  (IService<CustomerDTO> service)
    {
        _service = service;
    }

    // GET api/customers
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        //return Ok("get all");
        var customers = await _service.GetAllAsync();
        return Ok(customers);
    }

    // GET api/customers/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await _service.GetByIdAsync(id);
        if (customer == null) return NotFound();
        return Ok(customer);
    }

    // POST api/customers
    [HttpPost]
    public async Task<IActionResult> Create(CustomerDTO dto)
    {
        bool ok = await _service.AddAsync(dto);
        if (!ok) return BadRequest();
        return Ok(dto);
    }

    // PUT api/customers/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CustomerDTO dto)
    {
        if (id != dto.Id) return BadRequest();
        bool ok = await _service.UpdateAsync(dto);
        return ok ? NoContent() : NotFound();
    }

    // DELETE api/customers/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}