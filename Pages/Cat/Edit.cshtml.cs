using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PusaWeb.Data;
using PusaWeb.Models;

namespace PusaWeb.Pages.Cat
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Pusa Pusa { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Pusa = await _context.MgaPusa.FindAsync(id);

            if (Pusa == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var existing = await _context.MgaPusa.FindAsync(Pusa.CatId);
            if (existing == null) return NotFound();

            existing.CatName = Pusa.CatName;
            existing.BreedName = Pusa.BreedName;
            existing.Origin = Pusa.Origin;
            existing.Description = Pusa.Description;
            existing.LifeSpan = Pusa.LifeSpan;
            existing.Temperement = Pusa.Temperement;
            existing.ImageUrl = Pusa.ImageUrl;

            // HUWAG na itong gamitin: _context.Update(Pusa);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
