using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Magurean_Patricia_Lab2.Data;
using Magurean_Patricia_Lab2.Models;

namespace Magurean_Patricia_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Magurean_Patricia_Lab2.Data.Magurean_Patricia_Lab2Context _context;

        public DetailsModel(Magurean_Patricia_Lab2.Data.Magurean_Patricia_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;
        public async Task<IActionResult> OnGetAsync(int? ID)
        {
            if (ID == null)
            {
                return NotFound();
            }

            var book = await _context.Book.FirstOrDefaultAsync(m => m.ID == ID);
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
