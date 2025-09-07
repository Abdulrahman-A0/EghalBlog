using Microsoft.AspNetCore.Identity;

namespace EghalBlog.Models
{
    public class User : IdentityUser
    {
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual List<Post>? Posts { get; set; }
        public virtual List<Comment>? Comments { get; set; }
    }
}
