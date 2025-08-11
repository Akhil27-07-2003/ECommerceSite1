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
    public class DetailsModel : PageModel
    {
        private readonly ECommerceSite1.Data.ECommerceSite1Context _context;

        public DetailsModel(ECommerceSite1.Data.ECommerceSite1Context context)
        {
            _context = context;
        }

        public Product Product { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product.FirstOrDefaultAsync(m => m.Id == id);

            if (product is not null)
            {
                Product = product;

                return Page();
            }

            return NotFound();
        }
    }
}
