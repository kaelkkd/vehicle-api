using Microsoft.AspNetCore.Mvc;
using VehicleApi.Services;
using VehicleApi.Models;
using System.ComponentModel.DataAnnotations;
using VehicleApi.Models.DTO;

namespace VehicleApi.Controllers;

[ApiController]
[Route("vehicle/[controller]")]
[Produces("application/json")]
[Consumes("application/json")]

public class VehicleController : ControllerBase
{
    private readonly IVehicleService _vehicleService;

    public VehicleController(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ResVehicleDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var vehicles = await _vehicleService.GetAllVehicles();
        return Ok(vehicles);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResVehicleDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var vehicle = await _vehicleService.SearchById(id);
        return Ok(vehicle);
    }

    [HttpPost]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ReqVehicleDTO vehicle)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        await _vehicleService.AddVehicle(vehicle);
        return Ok(vehicle);
    }

    [HttpPut("update/{id}")]
    [ProducesResponseType(typeof(ResVehicleDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ReqVehicleDTO vehicle)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var updatedVehicle = await _vehicleService.UpdateVehicle(id, vehicle);
        if (updatedVehicle is null) return NotFound();

        return Ok(updatedVehicle);
    }

    [HttpDelete("delete/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var vehicle = await _vehicleService.Delete(id);
        if (!vehicle) return NotFound("The vehicle could not be found.");

        return NoContent();
    }
}