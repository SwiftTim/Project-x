using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NCBABudget.API.DTOs;
using NCBABudget.API.Security;
using NCBABudget.API.Services;

namespace NCBABudget.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.RequireDepartmentParticipant)]
public class VendorsController : ControllerBase
{
    private readonly IVendorService _vendorService;

    public VendorsController(IVendorService vendorService)
    {
        _vendorService = vendorService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResult<VendorDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? country = null,
        [FromQuery] string? status = null,
        [FromQuery] string? search = null)
    {
        var result = await _vendorService.GetVendorsAsync(page, pageSize, country, status, search);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(VendorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var vendor = await _vendorService.GetVendorByIdAsync(id);
        if (vendor == null) return NotFound();
        return Ok(vendor);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.RequireCommercialServices)]
    [ProducesResponseType(typeof(VendorDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateVendorDto dto)
    {
        var vendor = await _vendorService.CreateVendorAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = vendor.Id }, vendor);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.RequireCommercialServices)]
    [ProducesResponseType(typeof(VendorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] CreateVendorDto dto)
    {
        var vendor = await _vendorService.UpdateVendorAsync(id, dto);
        if (vendor == null) return NotFound();
        return Ok(vendor);
    }

    [HttpGet("{id:int}/services")]
    [ProducesResponseType(typeof(IEnumerable<VendorServiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServices(int id)
    {
        var services = await _vendorService.GetServicesForVendorAsync(id);
        return Ok(services);
    }

    [HttpPost("{id:int}/services")]
    [Authorize(Policy = PolicyNames.RequireCommercialServices)]
    [ProducesResponseType(typeof(VendorServiceDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateService(int id, [FromBody] CreateVendorServiceDto dto)
    {
        var service = await _vendorService.CreateServiceAsync(id, dto);
        return Ok(service);
    }

    [HttpPut("{id:int}/services/{serviceId:int}")]
    [Authorize(Policy = PolicyNames.RequireCommercialServices)]
    [ProducesResponseType(typeof(VendorServiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateService(int id, int serviceId, [FromBody] CreateVendorServiceDto dto)
    {
        var service = await _vendorService.UpdateServiceAsync(id, serviceId, dto);
        if (service == null) return NotFound();
        return Ok(service);
    }
}
