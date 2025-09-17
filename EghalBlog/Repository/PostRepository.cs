using EghalBlog.Data;
using EghalBlog.Models;

namespace EghalBlog.Repository
{
    public class PostRepository : Repository<Post>, IPostRepository
    {
        public PostRepository(AppDbContext context) : base(context)
        {
        }

        public List<Post> GetByCategory(int categoryId)
        {
            return dbSet.Where(p => p.CategoryId == categoryId).ToList();
        }

        public List<Post> GetByTitle(string title)
        {
            return dbSet.Where(p => p.Title
            .ToLower()
            .Contains(title.Trim().ToLower()))
            .ToList();
        }
    }
}
