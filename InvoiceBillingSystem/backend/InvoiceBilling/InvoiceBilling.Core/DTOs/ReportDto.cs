using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Core.DTOs
{

    public class SalesReportDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalInvoices { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }
        public List<InvoiceSummaryDto> Invoices { get; set; } = new();
    }

    public class InvoiceSummaryDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class DueReportDto
    {
        public int TotalOverdueInvoices { get; set; }
        public decimal TotalOverdueAmount { get; set; }
        public List<OverdueInvoiceDto> OverdueInvoices { get; set; } = new();
    }

    public class OverdueInvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int DaysPastDue { get; set; }
        public decimal BalanceAmount { get; set; }
    }

}
