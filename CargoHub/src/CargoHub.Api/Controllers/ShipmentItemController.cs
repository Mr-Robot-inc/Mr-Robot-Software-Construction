using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CargoHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipmentItemController : ControllerBase
{
    private readonly IShipmentItemService _shipmentItemService;

    public ShipmentItemController(IShipmentItemService shipmentItemService)
    {
        _shipmentItemService = shipmentItemService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShipmentItemDto>>> GetAll()
    {
        var shipmentItems = await _shipmentItemService.GetAllAsync();
        return Ok(shipmentItems );
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ShipmentItemDto?>> GetById(int id)
    {
        try
        {
            var shipmentItem = await _shipmentItemService.GetByIdAsync(id);
            return Ok(shipmentItem);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<ShipmentItemDto>> Create(CreateShipmentItemDto dto)
    {
        var createdShipmentItem = await _shipmentItemService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdShipmentItem.Id },
            createdShipmentItem);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ShipmentItemDto>> Update(
        int id, UpdateShipmentItemDto dto)
    {
        try
        {
            var updatedShipmentItem = await _shipmentItemService.UpdateAsync(id, dto);
            return Ok(updatedShipmentItem);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<bool?>> Delete(int id)
    {
        var deleted = await _shipmentItemService.DeleteAsync(id);
        return deleted is null ? NotFound() : Ok(deleted);
    }
}

