using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PusaWeb.Data;
using PusaWeb.Models;

namespace PusaWeb.Pages.Cat

{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

       public PusaWeb.Models.Pusa Pusa { get; set; }


        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Pusa = await _context.MgaPusa.FirstOrDefaultAsync(m => m.CatId == id);

            if (Pusa == null)
                return NotFound();

            return Page();
        }
    }
}
