using EghalBlog.Data;
using EghalBlog.Models;

namespace EghalBlog.Repository
{
    public class CommentRepository(AppDbContext _context) : Repository<Comment>(_context), ICommentRepository
    {
        private readonly AppDbContext context = _context;

        public List<Comment> GetByPostId(int postId)
        {
            return context.Comments.Where(c => c.PostId == postId).ToList();
        }
    }
}
