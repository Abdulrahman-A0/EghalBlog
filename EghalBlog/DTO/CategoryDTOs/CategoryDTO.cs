using System.ComponentModel.DataAnnotations;

namespace EghalBlog.DTO.CategoryDTOs
{
    public class CategoryDTO
    {
        [Required]
        public string Name { get; set; }
    }
}
