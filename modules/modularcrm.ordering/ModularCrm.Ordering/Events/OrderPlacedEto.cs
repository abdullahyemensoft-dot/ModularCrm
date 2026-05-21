using System;
using System.Collections.Generic;
using System.Text;

namespace ModularCrm.Ordering.Events
{

    public class OrderPlacedEto
    {
        public string CustomerName { get; set; } = null!;
        public Guid ProductId { get; set; }
    }
}
