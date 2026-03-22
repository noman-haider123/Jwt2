using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FirstProject.Models
{
    public class Register
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [Column("FullName")]
        public string Name { get; set; }
        [Required]
        [Column("EmailAddress")]
        [RegularExpression("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$", ErrorMessage = "The Email Format is Invalid")]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
