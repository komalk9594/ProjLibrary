using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(100)]
        public string Author { get; set; }

        [Required]
        [StringLength(13)]
        public string ISBN { get; set; }  

        public int PublishedYear { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Available copies cannot be negative.")]
        public int AvailableCopies { get; set; }

        public ICollection<BorrowRecord> BorrowRecords { get; set; }
    }
}
