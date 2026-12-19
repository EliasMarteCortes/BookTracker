using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookTracker.Models;

namespace BookTracker.Pages
{
    public class MyBooksModel : PageModel
    {
        private readonly BookTrackerContext _context;

        public MyBooksModel(BookTrackerContext context)
        {
            _context = context;
        }

        public List<ReadingEntry> Entries { get; set; } = new();

        public async Task OnGetAsync()
        {
            Entries = await _context.ReadingEntry.Include(e => e.Book).ToListAsync();
        }
    }
}
