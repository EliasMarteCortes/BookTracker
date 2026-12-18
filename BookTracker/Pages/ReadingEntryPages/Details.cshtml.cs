using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookTracker.Models;

namespace BookTracker.Pages.ReadingEntryPages;

public class DetailsModel : PageModel
{
    private readonly BookTrackerContext _context;
    public DetailsModel(BookTrackerContext context)
    {
        _context = context;
    }

    public ReadingEntry ReadingEntry { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var readingentry = await _context.ReadingEntry.Include(r => r.Book).FirstOrDefaultAsync(m => m.Id == id);
        if (readingentry is null)
        {
            return NotFound();
        }
        else
        {
            ReadingEntry = readingentry;
        }

        return Page();
    }
}
