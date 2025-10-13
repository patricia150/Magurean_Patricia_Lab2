using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Magurean_Patricia_Lab2.Data;
using Magurean_Patricia_Lab2.Models;

namespace Magurean_Patricia_Lab2.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly Magurean_Patricia_Lab2.Data.Magurean_Patricia_Lab2Context _context;

        public CreateModel(Magurean_Patricia_Lab2.Data.Magurean_Patricia_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Author Author { get; set; } = default!;
        public IActionResult OnGet()
        {
            return Page();
        }
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

         //   Console.WriteLine("Post triggered!");

            _context.Author.Add(Author);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
