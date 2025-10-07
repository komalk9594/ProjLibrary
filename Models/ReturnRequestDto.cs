using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    public class ReturnRequestDto
    {
        [Required] 
        public int BorrowId { get; set; }
    }
}
