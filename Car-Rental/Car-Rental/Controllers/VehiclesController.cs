using Services.DTOs;
using Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly IService<VehicleDTO> _service;

    public VehiclesController(IService<VehicleDTO> service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vehicles = await _service.GetAllAsync();
        return Ok(vehicles);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var v = await _service.GetByIdAsync(id);
        return v == null ? NotFound() : Ok(v);
    }

    [HttpPost]
    public async Task<IActionResult> Create(VehicleDTO dto)
    {
        bool ok = await _service.AddAsync(dto);
        return ok ? Ok(dto) : BadRequest();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, VehicleDTO dto)
    {
        if (id != dto.Id) return BadRequest();
        bool ok = await _service.UpdateAsync(dto);
        return ok   ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}