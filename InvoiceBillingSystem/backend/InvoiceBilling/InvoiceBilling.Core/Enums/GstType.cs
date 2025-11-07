using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Core.Enums
{
    public enum GstType
    {
        Intrastate = 0,  // CGST + SGST (same state मध्ये)
        Interstate = 1   // IGST (different state मध्ये)
    }
}
