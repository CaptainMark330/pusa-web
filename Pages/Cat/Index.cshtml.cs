using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PusaWeb.Data;
using PusaWeb.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PusaWeb.Pages.Cat

{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Ito ang kulang dati
        public IList<PusaWeb.Models.Pusa> MgaPusa { get; set; } = new List<PusaWeb.Models.Pusa>();

        public async Task OnGetAsync()
        {
            MgaPusa = await _context.MgaPusa.ToListAsync();
        }
    }
}
