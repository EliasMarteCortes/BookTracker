using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookTracker.Models;

namespace BookTracker.Pages.ReadingEntryPages;

public class CreateModel : PageModel
{
    private readonly BookTrackerContext _context;

    public CreateModel(BookTrackerContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public ReadingEntry ReadingEntry { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.ReadingEntry.Add(ReadingEntry);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
