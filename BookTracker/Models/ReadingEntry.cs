namespace BookTracker.Models
{
    public enum ReadingStatus
    {
        WantToRead,
        Reading,
        Finished
    }
    public class ReadingEntry
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        public ReadingStatus Status { get; set; }
        public DateTime? DateStarted { get; set; }
        public DateTime? DateFinished { get; set; }
        public int? Rating { get; set; }
        public string? Notes { get; set; }
    }
}
