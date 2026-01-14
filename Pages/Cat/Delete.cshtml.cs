using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PusaWeb.Data;
using PusaWeb.Models;

namespace PusaWeb.Pages.Cat
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Pusa Pusa { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Pusa = await _context.MgaPusa.FirstOrDefaultAsync(m => m.CatId == id);

            if (Pusa == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Pusa = await _context.MgaPusa.FindAsync(id);

            if (Pusa != null)
            {
                _context.MgaPusa.Remove(Pusa);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
