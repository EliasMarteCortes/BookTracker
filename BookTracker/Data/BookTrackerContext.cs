using Microsoft.EntityFrameworkCore;

public class BookTrackerContext(DbContextOptions<BookTrackerContext> options) : DbContext(options)
{
    public DbSet<BookTracker.Models.Book> Book { get; set; } = default!;
    public DbSet<BookTracker.Models.ReadingEntry> ReadingEntry { get; set; } = default!;
}
