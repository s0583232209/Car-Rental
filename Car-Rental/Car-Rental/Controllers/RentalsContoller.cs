using Services.DTOs;
using Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentalsController : ControllerBase
{
    private readonly IRentalService _service;

    public RentalsController(IRentalService service) => _service = service;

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
    public async Task<IActionResult> Create(CreateRentalRequestDTO dto)
    {
        var rental = await _service.OpenAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = rental.Id }, rental);
    }

    // PUT – סגירת השכרה (חישוב מחיר בתוך השירות)
    [HttpPut("{id}")]
    public async Task<IActionResult> CloseRental(int id)
    {
       
        var rental = await _service.CloseAsync(id);
        return rental != null ? Ok(rental) : NotFound();
    }

  
}