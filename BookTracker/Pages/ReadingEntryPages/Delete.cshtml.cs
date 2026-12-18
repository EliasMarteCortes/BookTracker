using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookTracker.Models;

namespace BookTracker.Pages.ReadingEntryPages;

public class DeleteModel : PageModel
{
    private readonly BookTrackerContext _context;

    public DeleteModel(BookTrackerContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var readingentry = await _context.ReadingEntry.FindAsync(id);
        if (readingentry != null)
        {
            ReadingEntry = readingentry;
            _context.ReadingEntry.Remove(ReadingEntry);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
