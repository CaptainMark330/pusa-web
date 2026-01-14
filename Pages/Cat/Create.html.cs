using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PusaWeb.Data;
using PusaWeb.Models;

namespace PusaWeb.Pages.Cat
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PusaWeb.Models.Pusa Pusa { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Handle file upload
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine("wwwroot/images", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                Pusa.ImageUrl = "/images/" + fileName;
            }

            // Save to DB
            _context.MgaPusa.Add(Pusa);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
        [BindProperty]
        
        [NotMapped]
        public IFormFile? ImageFile { get; set; } // For file upload

        public string ImageUrl { get; set; } = string.Empty; // Path ng saved file
    }
}
