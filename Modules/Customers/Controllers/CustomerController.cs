using DeliveryApi.Modules.Customers.Dtos;
using DeliveryApi.Modules.Customers.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryApi.Modules.Customers.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController(ICustomerService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CustomerResponseDto>>> GetAll()
    {
        var customers = await service.GetAllAsync();
        return Ok(customers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerResponseDto>> GetById(int id)
    {
        var customer = await service.GetByIdAsync(id);
        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponseDto>> Create([FromBody] CustomerCreateDto dto)
    {
        var created = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<CustomerResponseDto>> Patch(int id, [FromBody] CustomerPatchDto dto)
    {
        var updated = await service.PatchAsync(id, dto);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}