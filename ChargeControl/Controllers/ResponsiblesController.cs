using ChargeControl.Api.Contracts;
using ChargeControl.Api.Mappers;
using ChargeControl.Api.ViewModels;
using ChargeControl.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChargeControl.Api.Controllers;

[ApiController]
public class ResponsiblesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ResponsiblesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new responsible.
    /// </summary>
    /// <param name="request">Responsible creation payload.</param>
    /// <returns>The created responsible.</returns>
    [HttpPost]
    [Route("api/responsibles")]
    public async Task<IActionResult> CreateResponsibles([FromBody] ResponsibleRequest request)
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
                Message = "Name is required.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    field = "name"
                }
            });
        }

        var userName = request.Name.Trim();

        if (userName.Length > 200)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Name cannot exceed 200 characters.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    field = "name",
                    maxLength = 200
                }
            });
        }

        var responsible = ResponsibleMapper.CreateResponsibleEntity(request);

        _context.Responsibles.Add(responsible);
        await _context.SaveChangesAsync();

        var response = ResponsibleMapper.CreateResponsibleResponse(responsible);

        return CreatedAtAction(nameof(GetResponsibleById),
            new
            {
                id = responsible.Id
            },
            response
        );
    }

    /// <summary>
    /// Returns all responsibles.
    /// </summary>
    /// <returns>A list of responsibles.</returns>
    [HttpGet]
    [Route("api/responsibles")]
    public async Task<IActionResult> GetAllResponsibles()
    {
        var responsibles = await _context.Responsibles
            .AsNoTracking()
            .OrderBy(responsible => responsible.Id)
            .ToListAsync();

        var response = ResponsibleMapper.CreateResponsibleResponseList(responsibles);

        return Ok(response);
    }

    /// <summary>
    /// Returns a responsible by id.
    /// </summary>
    /// <param name="id">Responsible id.</param>
    /// <returns>A responsible when found.</returns>
    [HttpGet]
    [Route("api/responsibles/{id}")]
    public async Task<IActionResult> GetResponsibleById([FromRoute] int id)
    {
        if (id <= 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Id must be greater than zero.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    field = "id",
                    rule = "> 0"
                }
            });
        }

        var responsible = await _context.Responsibles
            .AsNoTracking()
            .FirstOrDefaultAsync(responsible => responsible.Id == id);

        if (responsible == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Message = $"Responsible not found for id= {id}.",
                Code = "NOT_FOUND"
            });
        }

        return Ok(ResponsibleMapper.CreateResponsibleResponse(responsible));
    }
}