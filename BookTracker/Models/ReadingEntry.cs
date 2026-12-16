using System.ComponentModel.DataAnnotations;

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

        [DataType(DataType.Date)]
        public DateTime? DateStarted { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateFinished { get; set; }

        public int? Rating { get; set; }
        public string? Notes { get; set; }
    }
}
