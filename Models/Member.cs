using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    public class Member
    {
        public int MemberId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number.")]
        public string Phone { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.Now;

        public ICollection<BorrowRecord> BorrowRecords { get; set; }
    }
}
