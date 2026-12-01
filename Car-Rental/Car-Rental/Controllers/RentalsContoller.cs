using Services.DTOs;
using Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentalsController : ControllerBase
{
    private readonly IService<RentalDTO> _service;

    public RentalsController(IService<RentalDTO> service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rentals = await _service.GetAllAsync();
        return Ok(rentals);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var r = await _service.GetByIdAsync(id);
        return r == null ? NotFound() : Ok(r);
    }

    // POST – פתיחת השכרה חדשה
    [HttpPost]
    public async Task<IActionResult> Create(RentalDTO dto)
    {
        bool ok = await _service.AddAsync(dto);
        return ok ? Ok(dto) : BadRequest();
    }

    // PUT – סגירת השכרה (חישוב מחיר בתוך השירות)
    [HttpPut("{id}")]
    public async Task<IActionResult> CloseRental(int id)
    {
        var rental = await _service.GetByIdAsync(id);
        if (rental == null) return NotFound();
        bool ok = await _service.UpdateAsync(rental);
        return ok ? Ok(rental) : BadRequest();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}