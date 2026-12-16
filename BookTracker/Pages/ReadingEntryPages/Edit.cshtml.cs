using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookTracker.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookTracker.Pages.ReadingEntryPages;

public class EditModel : PageModel
{
    private readonly BookTrackerContext _context;

    public EditModel(BookTrackerContext context)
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

        var readingentry = await _context.ReadingEntry.FirstOrDefaultAsync(m => m.Id == id);
        if (readingentry is null)
        {
            return NotFound();
        }
        ReadingEntry = readingentry;
        ViewData["BookId"] = new SelectList(_context.Book, "Id", "Title");
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            ViewData["BookId"] = new SelectList(_context.Book, "Id", "Title");
            return Page();
        }

        _context.Attach(ReadingEntry).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ReadingEntryExists(ReadingEntry.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool ReadingEntryExists(int id)
    {
        return _context.ReadingEntry.Any(e => e.Id == id);
    }
}
