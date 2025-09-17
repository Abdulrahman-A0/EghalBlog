using EghalBlog.Models;
using Microsoft.EntityFrameworkCore;

namespace EghalBlog.Repository
{
    public interface IPostRepository : IRepository<Post>
    {
        List<Post> GetByTitle(string title);
        List<Post> GetByCategory(int categoryId);
    }
}
