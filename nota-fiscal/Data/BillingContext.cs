using korp_projeto.servico_inventario.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace korp_projeto.servico_inventario.Data
{

    public class BillingContext : DbContext
    {
        public BillingContext(DbContextOptions<BillingContext> options)
            : base(options) { }

        public DbSet<Invoice> Invoices => Set<Invoice>();
    }
}
