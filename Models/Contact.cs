using System.ComponentModel.DataAnnotations;

namespace FirstProject.Models
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [RegularExpression("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$",ErrorMessage = "The Email Format is Invalid")]
        public string Email { get; set; }
        [Required]
        public int PhoneNumber { get; set; }
    }
}
