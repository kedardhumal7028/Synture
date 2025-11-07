using InvoiceBilling.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceBilling.Infrastructure.Repositories
{
    public interface IClientRepository : IRepository<Client>
    {
        Task<Client?> GetByEmailAsync(string email);
        Task<IEnumerable<Client>> GetActiveClientsAsync();
    }

}
