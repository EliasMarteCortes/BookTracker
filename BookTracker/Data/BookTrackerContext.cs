using Microsoft.EntityFrameworkCore;

public class BookTrackerContext(DbContextOptions<BookTrackerContext> options) : DbContext(options)
{
    public DbSet<BookTracker.Models.Book> Book { get; set; } = default!;
}
