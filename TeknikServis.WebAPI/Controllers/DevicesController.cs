using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeknikServis.Business.Abstract;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.WebAPI.Controllers;


[ApiController]
[Route("api/[Controller]")]
[Authorize]
public class DevicesController : ControllerBase
{
    private readonly IDeviceService _deviceServices;
    public DevicesController(IDeviceService deviceService) => _deviceServices = deviceService;


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DeviceCreateDto dto)
    {
        
        try
        {
            var device = await _deviceServices.AddDeviceAsync(dto);
            return Created(string.Empty, device);
        }
        catch (KeyNotFoundException ex) {return NotFound(new {message = ex.Message}); }
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId) => Ok(await _deviceServices.GetDevicesByUserIdAsync(userId));
}