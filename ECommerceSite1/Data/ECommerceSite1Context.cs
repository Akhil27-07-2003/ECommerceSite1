using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ECommerceSite1.Models;

namespace ECommerceSite1.Data
{
    public class ECommerceSite1Context : DbContext
    {
        public ECommerceSite1Context (DbContextOptions<ECommerceSite1Context> options)
            : base(options)
        {
        }

        public DbSet<ECommerceSite1.Models.Product> Product { get; set; } = default!;
    }
}
