using korp_projeto.servico_inventario.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace korp_projeto.servico_inventario.Data
{
        public class InventoryContext : DbContext
        {
            public InventoryContext(DbContextOptions<InventoryContext> options)
                : base(options) { }

            public DbSet<Produto> Products => Set<Produto>();
        }
}
