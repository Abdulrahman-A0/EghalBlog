using System.ComponentModel.DataAnnotations;

namespace EghalBlog.DTO.UserDTOs
{
    public class UserRegisterDTO
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password Confirmation doesn't match")]
        public string ConfirmPassword { get; set; }
    }
}
