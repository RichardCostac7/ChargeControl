using ChargeControl.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChargeControl.Core.Entities
{
    public class Charge
    {
        public int Id { get; set; }

        public int PaymentPlanId { get; set; }
        public PaymentPlan? PaymentPlan { get; set; }

        public decimal Amount { get; set; }

        // Postgres lida muito bem com "date".
        public DateOnly DueDate { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        // Status "real" armazenado (Issued/Paid/Cancelled).
        public ChargeStatus Status { get; set; } = ChargeStatus.ISSUED;

        // Código gerado da cobrança (vamos gerar no Service depois)
        public string Code { get; set; } = string.Empty;

        public List<Payment> Payments { get; set; } = new();
    }
}
