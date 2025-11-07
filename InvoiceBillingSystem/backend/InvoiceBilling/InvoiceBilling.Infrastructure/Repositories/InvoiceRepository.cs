using InvoiceBilling.Core.Entities;
using InvoiceBilling.Core.Enums;
using InvoiceBilling.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Infrastructure.Repositories
{

    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
    {
        public InvoiceRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Invoice सगळ्या details सोबत मिळवणे (Client, Items, Payments, etc.)
        public async Task<Invoice?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(i => i.Client)
                .Include(i => i.Items)
                    .ThenInclude(item => item.Product)
                .Include(i => i.Payments)
                .Include(i => i.Reminders)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        // Specific client चे सगळे invoices मिळवणे
        public async Task<IEnumerable<Invoice>> GetByClientIdAsync(int clientId)
        {
            return await _dbSet
                .Include(i => i.Client)
                .Include(i => i.Items)
                .Where(i => i.ClientId == clientId)
                .OrderByDescending(i => i.InvoiceDate)
                .ToListAsync();
        }

        // Overdue (मुदत संपलेले) invoices मिळवणे
        public async Task<IEnumerable<Invoice>> GetOverdueInvoicesAsync()
        {
            var today = DateTime.UtcNow.Date;
            return await _dbSet
                .Include(i => i.Client)
                .Where(i => i.DueDate < today &&
                           i.BalanceAmount > 0 &&
                           i.Status != InvoiceStatus.Paid &&
                           i.Status != InvoiceStatus.Cancelled)
                .OrderBy(i => i.DueDate)
                .ToListAsync();
        }

        // Date range नुसार invoices मिळवणे
        public async Task<IEnumerable<Invoice>> GetInvoicesByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            return await _dbSet
                .Include(i => i.Client)
                .Include(i => i.Items)
                .Where(i => i.InvoiceDate >= fromDate && i.InvoiceDate <= toDate)
                .OrderByDescending(i => i.InvoiceDate)
                .ToListAsync();
        }

        // Status नुसार invoices मिळवणे
        public async Task<IEnumerable<Invoice>> GetInvoicesByStatusAsync(InvoiceStatus status)
        {
            return await _dbSet
                .Include(i => i.Client)
                .Where(i => i.Status == status)
                .OrderByDescending(i => i.InvoiceDate)
                .ToListAsync();
        }

        // नवीन invoice number generate करणे (Format: INV-YYYYMM-0001)
        public async Task<string> GenerateInvoiceNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var month = DateTime.UtcNow.Month;

            // त्या महिन्यातला शेवटचा invoice शोधा
            var lastInvoice = await _dbSet
                .Where(i => i.InvoiceDate.Year == year && i.InvoiceDate.Month == month)
                .OrderByDescending(i => i.InvoiceNumber)
                .FirstOrDefaultAsync();

            int sequence = 1;
            if (lastInvoice != null && !string.IsNullOrEmpty(lastInvoice.InvoiceNumber))
            {
                var parts = lastInvoice.InvoiceNumber.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int lastSequence))
                {
                    sequence = lastSequence + 1;
                }
            }

            return $"INV-{year}{month:D2}-{sequence:D4}";
        }
    }

}
