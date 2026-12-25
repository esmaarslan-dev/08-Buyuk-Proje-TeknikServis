using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeknikServis.Business.Abstract;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SparePartsController : ControllerBase
{
    private readonly ISparePartService _partService;
    public SparePartsController(ISparePartService partService) => _partService = partService;


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SparePartCreateDto dto)
    {

        try
        {
            var part = await _partService.AddSparePartAsync(dto);
            return Created(string.Empty, part);
        }
        catch (InvalidOperationException ex) {return BadRequest(new {message = ex.Message}); }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _partService.GetAllActivePartsAsync());
}