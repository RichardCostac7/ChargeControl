using ChargeControl.Api.ViewModels.PaymentPlans;
using ChargeControl.Core.Entities;
using ChargeControl.Core.Enums;
using System.Globalization;
using System.Runtime.InteropServices;

namespace ChargeControl.Api.Mappers.PaymentPlans;

public static class PaymentPlanMapper
{
    public static List<Charge> CreateChargeEntities(PaymentPlanRequest request)
    {
        return request.Charges.Select(chargeRequest =>
        {
            DateOnly chargeDueDate = ParseChargeDueDate(chargeRequest.DueDate);

            return new Charge
            {
                Amount = chargeRequest.Amount,
                DueDate = chargeDueDate,
                PaymentMethod = (PaymentMethod)chargeRequest.PaymentMethod,
                Status = ChargeStatus.ISSUED,
                Code = CreateChargeCode(chargeDueDate)
            };
        }).ToList();
    }

    public static PaymentPlan PaymentPlanRequest(PaymentPlanRequest request,
        List<Charge> charges)
    {
        return new PaymentPlan
        {
            ResponsibleId = request.ResponsibleId,
            CostCenterId = request.CostCenterId,
            TotalAmount = request.TotalAmount,
            Charges = charges
        };
    }

    public static PaymentPlanResponse CreatePaymentPlanResponse(
        PaymentPlan paymentPlan)
    {
        return new PaymentPlanResponse
        {
            Id = paymentPlan.Id,
            ResponsibleId = paymentPlan.ResponsibleId,
            CostCenterId = paymentPlan.CostCenterId,
            TotalAmount = paymentPlan.TotalAmount,
            Charges = paymentPlan.Charges.Select(charge => new PaymentPlanResponse.ChargeItemResponse
            {
                Id = charge.Id,
                Amount = charge.Amount,
                DueDate = charge.DueDate.ToString("yyyy-MM-dd"),
                PaymentMethod = (int)charge.PaymentMethod,
                Status = charge.Status.ToString(),
                Code = charge.Code
            }).ToList()
        };
    }

    private static DateOnly ParseChargeDueDate(string chargeDueDateString)
    {
        if (!DateOnly.TryParseExact(
                chargeDueDateString.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly chargeDueDate))
        {
            throw new FormatException("DueDate must be yyyy-MM-dd.");
        }

        return chargeDueDate;
    }

    private static string CreateChargeCode(DateOnly chargeDueDate)
    {
        int randomChargeCode = Random.Shared.Next(100000, 999999);
        return $"CHG-{chargeDueDate:yyyyMMdd}-{randomChargeCode}";
    }
}