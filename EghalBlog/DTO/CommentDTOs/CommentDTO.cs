using System.ComponentModel.DataAnnotations;

namespace EghalBlog.DTO.CommentDTOs
{
    public class CommentDTO
    {
        [Required(ErrorMessage = "Can't submit empty comment")]
        public string Content { get; set; }
    }
}
