namespace EghalBlog.DTO.PostDTOs
{
    public class PostResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UserName { get; set; }
        public string CategoryName { get; set; }
    }
}
