using System.ComponentModel.DataAnnotations;

namespace EghalBlog.DTO.UserDTOs
{
    public class UserEditDTO
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }
    }
}
