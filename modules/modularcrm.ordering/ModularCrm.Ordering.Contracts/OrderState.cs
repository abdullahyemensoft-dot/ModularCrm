using System;
using System.Collections.Generic;
using System.Text;

namespace ModularCrm.Ordering
{
    public enum OrderState : byte
    {
        Placed = 0,
        Delivered = 1,
        Canceled = 2
    }
}
