using ChargeControl.Api.Contracts;
using ChargeControl.Api.ViewModels;
using ChargeControl.Core.Entities;
using ChargeControl.Core.Enums;
using ChargeControl.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChargeControl.Api.Controllers;

[ApiController]
public class ChargesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ChargesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Cancels a charge by id.
    /// </summary>
    /// <remarks>
    /// It is not allowed to cancel a paid charge.
    /// </remarks>
    [HttpPost]
    [Route("api/charges/{id}/cancel")]
    public async Task<IActionResult> CancelChargeById([FromRoute] int id)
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

        var charge = await _context.Charges
            .FirstOrDefaultAsync(charge => charge.Id == id);

        if (charge == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Message = $"Charge not found for id= {id}.",
                Code = "NOT_FOUND"
            });
        }

        if (charge.Status == ChargeStatus.PAID)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = $"Charge cannot be cancelled because chargeId= {id} is PAID.",
                Code = "BUSINESS_RULE_VIOLATION",
                Details = new
                {
                    chargeId = id,
                    status = charge.Status.ToString()
                }
            });
        }

        if (charge.Status == ChargeStatus.CANCELLED)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = $"Charge cannot be cancelled because chargeId= {id} is already CANCELLED.",
                Code = "BUSINESS_RULE_VIOLATION",
                Details = new
                {
                    chargeId = id,
                    status = charge.Status.ToString()
                }
            });
        }

        charge.Status = ChargeStatus.CANCELLED;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Registers a payment for a charge.
    /// </summary>
    /// <remarks>
    /// It is not allowed to pay a cancelled charge.
    /// </remarks>
    [HttpPost]
    [Route("api/charges/{id}/payments")]
    public async Task<IActionResult> CreateChargePayments([FromRoute] int id, [FromBody] ChargesPaymentRequest request)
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

        if (request == null)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Request body cannot be null.",
                Code = "VALIDATION_ERROR"
            });
        }

        if (request.Amount <= 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Amount must be greater than zero.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    field = "amount",
                    rule = "> 0"
                }
            });
        }

        var charge = await _context.Charges
            .FirstOrDefaultAsync(charge => charge.Id == id);

        if (charge == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Message = $"Charge not found for id= {id}.",
                Code = "NOT_FOUND"
            });
        }

        if (charge.Status == ChargeStatus.CANCELLED)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = $"Payment is not allowed because chargeId= {id} is CANCELLED.",
                Code = "BUSINESS_RULE_VIOLATION",
                Details = new
                {
                    chargeId = id,
                    status = charge.Status.ToString()
                }
            });
        }

        if (charge.Status == ChargeStatus.PAID)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = $"Payment is not allowed because chargeId= {id} is already PAID.",
                Code = "BUSINESS_RULE_VIOLATION",
                Details = new
                {
                    chargeId = id,
                    status = charge.Status.ToString()
                }
            });
        }

        decimal paymentsTotalAmount = await _context.Payments
            .AsNoTracking()
            .Where(payment => payment.ChargeId == id)
            .SumAsync(payment => payment.Amount);

        decimal chargeRemainingAmount = charge.Amount - paymentsTotalAmount;

        if (request.Amount > chargeRemainingAmount)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = $"Payment amount cannot exceed the remaining amount. remainingAmount={chargeRemainingAmount}, paymentAmount={request.Amount}.",
                Code = "BUSINESS_RULE_VIOLATION",
                Details = new
                {
                    chargeId = id,
                    remainingAmount = chargeRemainingAmount,
                    paymentAmount = request.Amount
                }
            });
        }

        var payment = new Payment
        {
            ChargeId = id,
            Amount = request.Amount,
            PaidAtUtc = DateTime.UtcNow
        };

        _context.Payments.Add(payment);

        decimal paymentsTotalAmountAfter = paymentsTotalAmount + request.Amount;

        if (paymentsTotalAmountAfter == charge.Amount)
        {
            charge.Status = ChargeStatus.PAID;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Parcial: não fecha a cobrança
        await _context.SaveChangesAsync();

        decimal chargeRemainingAmountAfter = charge.Amount - paymentsTotalAmountAfter;

        return Ok(new
        {
            message = $"Partial payment registered for chargeId= {id}. remainingAmount= {chargeRemainingAmountAfter}.",
            chargeId = id,
            chargeAmount = charge.Amount,
            paidTotalAmount = paymentsTotalAmountAfter,
            remainingAmount = chargeRemainingAmountAfter,
            status = charge.Status.ToString()
        });
    }
}