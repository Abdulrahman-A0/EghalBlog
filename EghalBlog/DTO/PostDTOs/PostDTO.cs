using System.ComponentModel.DataAnnotations;

namespace EghalBlog.DTO.PostDTOs
{

    public class PostDTO
    {
        [Required(ErrorMessage = "Enter A Post Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Content Can't be empty")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Choose Post Category")]
        public int CategoryId { get; set; }
    }
}
