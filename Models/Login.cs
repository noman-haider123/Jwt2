using System.ComponentModel.DataAnnotations;

namespace FirstProject.Models
{
    public class Login
    {
        [Required]
        [RegularExpression("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$", ErrorMessage = "The Email Format is Invalid")]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
