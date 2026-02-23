using ChargeControl.Api.Contracts;
using ChargeControl.Api.Mappers;
using ChargeControl.Api.Mappers.CostCenters;
using ChargeControl.Api.ViewModels;
using ChargeControl.Core.Entities;
using ChargeControl.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChargeControl.Api.Controllers;

[ApiController]
public class CostCentersController : ControllerBase
{
    private readonly AppDbContext _context;

    public CostCentersController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new cost center.
    /// </summary>
    [HttpPost]
    [Route("api/cost-centers")]
    public async Task<IActionResult> CreateCostCenters([FromBody] CostCenterRequest request)
    {
        if (request == null)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Request body cannot be null.",
                Code = "VALIDATION_ERROR"
            });
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Name of Cost Center is required.",
                Code = "VALIDATION_ERROR",
                Details = new { field = "name" }
            });
        }

        var costCenterName = request.Name.Trim();

        if (costCenterName.Length > 200)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Name of Cost Center cannot exceed 200 characters.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    field = "name",
                    maxLength = 200
                }
            });
        }

        var costCenter = CostCenterMapper.CreateCostCenterEntity(request);

        _context.CostCenters.Add(costCenter);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetCostCenterById),
            new
            {
                id = costCenter.Id
            },
            CostCenterMapper.CreateCostCenterResponse(costCenter)
        );
    }

    /// <summary>
    /// Returns all cost centers.
    /// </summary>
    [HttpGet]
    [Route("api/cost-centers")]
    public async Task<IActionResult> GetAllCostCenters()
    {
        var costCenters = await _context.CostCenters
            .AsNoTracking()
            .OrderBy(costCenter => costCenter.Id)
            .ToListAsync();

        var response = CostCenterMapper.CreateCostCenterResponseList(costCenters);

        return Ok(response);
    }

    /// <summary>
    /// Returns a cost center by id.
    /// </summary>
    [HttpGet]
    [Route("api/cost-centers/{id}")]
    public async Task<IActionResult> GetCostCenterById([FromRoute] int id)
    {
        if (id <= 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Id must be greater than zero.",
                Code = "VALIDATION_ERROR"
            });
        }

        var costCenter = await _context.CostCenters
            .AsNoTracking()
            .FirstOrDefaultAsync(costCenter => costCenter.Id == id);

        if (costCenter == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Message = $"CostCenter not found for id= {id}.",
                Code = "NOT_FOUND"
            });
        }

        return Ok(
            CostCenterMapper.CreateCostCenterResponse(costCenter)
        );
    }

    /// <summary>
    /// Deletes a cost center by id.
    /// </summary>
    [HttpDelete]
    [Route("api/cost-centers/{id}")]
    public async Task<IActionResult> DeleteCostCenterById([FromRoute] int id)
    {
        if (id <= 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Id must be greater than zero.",
                Code = "VALIDATION_ERROR"
            });
        }

        var costCenter = await _context.CostCenters
            .FirstOrDefaultAsync(costCenter => costCenter.Id == id);

        if (costCenter == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Message = $"CostCenter not found for id= {id}.",
                Code = "NOT_FOUND"
            });
        }

        _context.CostCenters.Remove(costCenter);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}