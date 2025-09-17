using EghalBlog.Models;

namespace EghalBlog.Repository
{
    public interface ICommentRepository : IRepository<Comment>
    {
        List<Comment> GetByPostId(int postId);
    }
}
