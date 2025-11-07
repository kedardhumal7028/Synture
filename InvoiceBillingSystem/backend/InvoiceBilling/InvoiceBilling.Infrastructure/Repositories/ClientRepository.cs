using InvoiceBilling.Core.Entities;
using InvoiceBilling.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Infrastructure.Repositories
{
    public class ClientRepository : Repository<Client>, IClientRepository
    {
        public ClientRepository(ApplicationDbContext context) : base(context)
        {
        }

        
        public async Task<Client?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
        }

        
        public async Task<IEnumerable<Client>> GetActiveClientsAsync()
        {
            return await _dbSet.Where(c => c.IsActive).ToListAsync();
        }
    }
}
