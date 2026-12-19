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

        public List<ReadingEntry> Reading { get; set; } = new();
        public List<ReadingEntry> WantToRead { get; set; } = new();
        public List<ReadingEntry> Finished { get; set; } = new();

        public async Task OnGetAsync()
        {
            var entries = await _context.ReadingEntry.Include(e => e.Book).ToListAsync();

            Reading = entries.Where(e => e.Status == ReadingStatus.Reading).ToList();
            WantToRead = entries.Where(e => e.Status == ReadingStatus.WantToRead).ToList();
            Finished = entries.Where(e => e.Status == ReadingStatus.Finished).OrderByDescending(e => e.DateFinished).ToList();
        }
    }
}
