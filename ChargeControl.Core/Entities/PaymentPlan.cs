using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ChargeControl.Core.Entities
{
    public class PaymentPlan
    {
        public int Id { get; set; }

        public int ResponsibleId { get; set; }
        public Responsible? Responsible { get; set; }

        public int CostCenterId { get; set; }
        public CostCenter? CostCenter { get; set; }

        public decimal TotalAmount { get; set; }

        public List<Charge> Charges { get; set; } = new();
    }
}
