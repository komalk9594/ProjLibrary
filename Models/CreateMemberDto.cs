using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    public class CreateMemberDto
    {

        [Required] 
        public string Name { get; set; }
        [Required, EmailAddress] 
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
