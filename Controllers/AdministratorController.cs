using Microsoft.AspNetCore.Mvc;
using VehicleApi.Services;
using VehicleApi.Models;
using System.ComponentModel.DataAnnotations;
using VehicleApi.Models.DTO;

namespace VehicleApi.Controllers;

[ApiController]
[Route("admin/[controller]")]
[Produces("application/json")]
[Consumes("application/json")]
public class AdministratorController : ControllerBase
{
    private readonly IAdministratorService _adminService;

    public AdministratorController(IAdministratorService adminService)
    {
        _adminService = adminService;
    }

    [EndpointSummary("Get all admins.")]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ResAdminstratorDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var admins = await _adminService.GetAll();
        return Ok(admins);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResAdminstratorDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var admin = await _adminService.SearchById(id);
        return Ok(admin);
    }

    [HttpPut("update/{id}")]
    [ProducesResponseType(typeof(ResAdminstratorDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ReqAdministratorDTO admin)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var updatedAdmin = await _adminService.UpdateAdministrator(admin, id);
        if (updatedAdmin is null) return NotFound();

        return Ok(updatedAdmin);
    }


}

    // [HttpPost]
    // [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    // [ProducesResponseType(StatusCodes.Status400BadRequest)]
    // public async Task<IActionResult> Create([FromBody] ReqAdministratorDTO admin)
    // {
    //     if (!ModelState.IsValid) return BadRequest(ModelState);

    //     await _adminService.
    // }

    // [HttpDelete("admin/delete/{id}")]
    // [ProducesResponseType(StatusCodes.Status204NoContent)]
    // [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    // public async Task<IActionResult> Delete([FromRoute] int id)
    // {
    //     var admin = await _adminService.Delete(id);   
    // }