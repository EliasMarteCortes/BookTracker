using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookTracker.Models;

namespace BookTracker.Pages.ReadingEntryPages;

public class IndexModel : PageModel
{
    private readonly BookTrackerContext _context;

    public IndexModel(BookTrackerContext context)
    {
        _context = context;
    }

    public IList<ReadingEntry> ReadingEntry { get; set; } = default!;

    public async Task OnGetAsync()
    {
        ReadingEntry = await _context.ReadingEntry.Include(r => r.Book).ToListAsync();
    }
}
