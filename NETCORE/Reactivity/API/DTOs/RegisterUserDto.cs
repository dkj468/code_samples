using System.ComponentModel.DataAnnotations;

namespace API.DTOs {

    public class RegisterUserDto {
        [Required]
        public string DisplayName { get; set; }

        [EmailAddress]
        [Required]
        public string Email { get; set; }
        [Required]
        [RegularExpression("(?=.*\\d)(?=.*[a-z])(?=.*[A-Z]).{4,8}$", ErrorMessage = "Password must be complex")]
        public string Password { get; set; }

        [Required]
        public string UserName { get; set; }

    }
}