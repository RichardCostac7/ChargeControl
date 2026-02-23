using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChargeControl.Core.Entities
{
    public class Payment
    {
        public int Id { get; set; }

        public int ChargeId { get; set; }
        public Charge? Charge { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaidAtUtc { get; set; }
    }
}
