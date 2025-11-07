using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Core.Enums
{
    public enum InvoiceStatus
    {
        Draft = 0,
        Sent = 1,
        PartiallyPaid = 2,
        Paid = 3,
        Overdue = 4,
        Cancelled = 5
    }
}
