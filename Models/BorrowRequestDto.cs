using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    public class BorrowRequestDto
    {
        [Required] 
        public int MemberId { get; set; }
        [Required] 
        public int BookId { get; set; }
    }
}
