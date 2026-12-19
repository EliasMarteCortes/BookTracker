using System.ComponentModel.DataAnnotations;

namespace BookTracker.Models
{
    public enum ReadingStatus
    {
        [Display(Name = "Want to Read")]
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

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int? Rating { get; set; }
        public string? Notes { get; set; }
    }
}
