namespace ChargeControl.Api.ViewModels.PaymentPlans;

public class PaymentPlanRequest
{
    public int ResponsibleId { get; set; }
    public int CostCenterId { get; set; }
    public decimal TotalAmount { get; set; }

    public List<CreatePaymentPlanChargeRequest> Charges { get; set; } = new();
}
public class PaymentPlanResponse
{
    public int Id { get; set; }
    public int ResponsibleId { get; set; }
    public int CostCenterId { get; set; }
    public decimal TotalAmount { get; set; }

    public List<ChargeItemResponse> Charges { get; set; } = new();

    public class ChargeItemResponse
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string DueDate { get; set; } = string.Empty; // yyyy-MM-dd
        public int PaymentMethod { get; set; }              // 1/2
        public string Status { get; set; } = string.Empty;  // Issued/Paid/Cancelled (Overdue entra depois via consulta)
        public string Code { get; set; } = string.Empty;
    }
}
public class CreatePaymentPlanChargeRequest
{
    public decimal Amount { get; set; }
    public string DueDate { get; set; } = string.Empty;
    public int PaymentMethod { get; set; }
}
