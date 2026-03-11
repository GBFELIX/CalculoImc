using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IMC.Models;

namespace IMC.Data
{
    public class IMCContext : DbContext
    {
        public IMCContext (DbContextOptions<IMCContext> options)
            : base(options)
        {
        }

        public DbSet<IMC.Models.Medidas> Medidas { get; set; } = default!;
    }
}
