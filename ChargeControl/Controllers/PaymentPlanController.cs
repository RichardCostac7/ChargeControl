using ChargeControl.Api.Contracts;
using ChargeControl.Api.Mappers.PaymentPlans;
using ChargeControl.Api.ViewModels.PaymentPlans;
using ChargeControl.Core.Enums;
using ChargeControl.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChargeControl.Api.Controllers;

[ApiController]
public class PaymentPlansController : ControllerBase
{
    private readonly AppDbContext _context;

    public PaymentPlansController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a payment plan with its charges.
    /// </summary>
    /// <remarks>
    /// TotalAmount must match the sum of Charges.Amount.
    /// DueDate must be in format yyyy-MM-dd.
    /// PaymentMethod: 1=Boleto, 2=Pix.
    /// </remarks>
    [HttpPost]
    [Route("api/payment-plans")]
    public async Task<IActionResult> CreatePaymentPlans([FromBody] PaymentPlanRequest request)
    {
        if (request == null)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Request body cannot be null.",
                Code = "VALIDATION_ERROR"
            });
        }

        if (request.ResponsibleId <= 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "ResponsibleId must be greater than zero.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    field = "responsibleId",
                    rule = "> 0"
                }
            });
        }

        if (request.CostCenterId <= 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "CostCenterId must be greater than zero.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    field = "costCenterId",
                    rule = "> 0"
                }
            });
        }

        if (request.TotalAmount <= 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "TotalAmount must be greater than zero.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    field = "totalAmount",
                    rule = "> 0"
                }
            });
        }

        if (request.Charges == null || request.Charges.Count == 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Charges must contain at least one item.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    field = "charges",
                    rule = "minItems = 1"
                }
            });
        }

        bool responsibleExists = await _context.Responsibles
            .AsNoTracking()
            .AnyAsync(responsible => responsible.Id == request.ResponsibleId);

        if (!responsibleExists)
        {
            return NotFound(new ApiErrorResponse
            {
                Message = $"Responsible not found for id= {request.ResponsibleId}.",
                Code = "NOT_FOUND"
            });
        }

        bool costCenterExists = await _context.CostCenters
            .AsNoTracking()
            .AnyAsync(costCenter => costCenter.Id == request.CostCenterId);

        if (!costCenterExists)
        {
            return NotFound(new ApiErrorResponse
            {
                Message = $"CostCenter not found for id= {request.CostCenterId}.",
                Code = "NOT_FOUND"
            });
        }

        decimal chargesTotalAmount = 0m;

        for (int chargeIndex = 0; chargeIndex < request.Charges.Count; chargeIndex++)
        {
            var chargeRequest = request.Charges[chargeIndex];

            if (chargeRequest.Amount <= 0)
            {
                return BadRequest(new ApiErrorResponse
                {
                    Message = $"Charges[{chargeIndex}].Amount must be greater than zero.",
                    Code = "VALIDATION_ERROR",
                    Details = new
                    {
                        field = $"charges[{chargeIndex}].amount",
                        rule = "> 0"
                    }
                });
            }

            // Validar payment method (1= Boleto, 2= Pix)
            bool paymentMethodIsValid = Enum.IsDefined(typeof(PaymentMethod), chargeRequest.PaymentMethod);

            if (!paymentMethodIsValid)
            {
                return BadRequest(new ApiErrorResponse
                {
                    Message = $"Charges[{chargeIndex}].PaymentMethod is invalid. Allowed values: 1= Boleto, 2= Pix.",
                    Code = "VALIDATION_ERROR",
                    Details = new
                    {
                        field = $"charges[{chargeIndex}].paymentMethod",
                        allowed = new[] { 1, 2 }
                    }
                });
            }

            // validação de data
            string chargeDueDate = chargeRequest.DueDate;

            if (string.IsNullOrWhiteSpace(chargeDueDate))
            {
                return BadRequest(new ApiErrorResponse
                {
                    Message = $"Charges[{chargeIndex}].DueDate is required in format yyyy-MM-dd.",
                    Code = "VALIDATION_ERROR",
                    Details = new
                    {
                        field = $"charges[{chargeIndex}].dueDate",
                        format = "yyyy-MM-dd"
                    }
                });
            }

            bool chargeDueDateParsed = DateOnly.TryParseExact(
                chargeDueDate.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out _);

            if (!chargeDueDateParsed)
            {
                return BadRequest(new ApiErrorResponse
                {
                    Message = $"Charges[{chargeIndex}].DueDate must be in ISO format yyyy-MM-dd (e.g. 2026-02-22).",
                    Code = "VALIDATION_ERROR",
                    Details = new
                    {
                        field = $"charges[{chargeIndex}].dueDate",
                        format = "yyyy-MM-dd"
                    }
                });
            }

            chargesTotalAmount += chargeRequest.Amount;
        }

        decimal paymentPlanTotalAmount = request.TotalAmount;

        if (paymentPlanTotalAmount != chargesTotalAmount)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = $"TotalAmount must match the sum of Charges.Amount. TotalAmount={paymentPlanTotalAmount}, ChargesSum={chargesTotalAmount}.",
                Code = "VALIDATION_ERROR",
                Details = new
                {
                    totalAmount = paymentPlanTotalAmount,
                    chargesSum = chargesTotalAmount
                }
            });
        }

        var charges = PaymentPlanMapper.CreateChargeEntities(request);
        var paymentPlan = PaymentPlanMapper.PaymentPlanRequest(request, charges);

        _context.PaymentPlans.Add(paymentPlan);
        await _context.SaveChangesAsync();

        var createdPaymentPlan = await _context.PaymentPlans
            .AsNoTracking()
            .Include(plan => plan.Charges)
            .FirstAsync(plan => plan.Id == paymentPlan.Id);

        return CreatedAtAction(nameof(GetPaymentPlanById),
            new
            {
                id = createdPaymentPlan.Id
            },
            PaymentPlanMapper.CreatePaymentPlanResponse(createdPaymentPlan)
        );
    }

    /// <summary>
    /// Returns all payment plans.
    /// </summary>
    [HttpGet]
    [Route("api/payment-plans")]
    public async Task<IActionResult> GetAllPaymentPlans()
    {
        var paymentPlans = await _context.PaymentPlans
            .AsNoTracking()
            .Include(plan => plan.Charges)
            .OrderBy(plan => plan.Id)
            .ToListAsync();

        var response = paymentPlans
            .Select(plan => PaymentPlanMapper.CreatePaymentPlanResponse(plan))
            .ToList();

        return Ok(response);
    }

    /// <summary>
    /// Returns a payment plan by id.
    /// </summary>
    [HttpGet]
    [Route("api/payment-plans/{id}")]
    public async Task<IActionResult> GetPaymentPlanById([FromRoute] int id)
    {
        if (id <= 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Id must be greater than zero.",
                Code = "VALIDATION_ERROR",
                Details = new { field = "id", rule = "> 0" }
            });
        }

        var paymentPlan = await _context.PaymentPlans
            .AsNoTracking()
            .Include(plan => plan.Charges)
            .FirstOrDefaultAsync(plan => plan.Id == id);

        if (paymentPlan == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Message = $"PaymentPlan not found for id={id}.",
                Code = "NOT_FOUND"
            });
        }
        var response = PaymentPlanMapper.CreatePaymentPlanResponse(paymentPlan);
        return Ok(response);
    }
}