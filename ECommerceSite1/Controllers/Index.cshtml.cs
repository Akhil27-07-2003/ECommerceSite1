using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ECommerceSite1.Data;
using ECommerceSite1.Models;

namespace ECommerceSite1.Controllers
{
    public class IndexModel : PageModel
    {
        private readonly ECommerceSite1.Data.ECommerceSite1Context _context;

        public IndexModel(ECommerceSite1.Data.ECommerceSite1Context context)
        {
            _context = context;
        }

        public IList<Product> Product { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Product = await _context.Product
                .Include(p => p.Category).ToListAsync();
        }
    }
}
