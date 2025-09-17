using EghalBlog.Models;

namespace EghalBlog.Repository.unitOfWork
{
    public interface IUnitOfWork
    {
        IRepository<Category> Categories { get; }
        IPostRepository Posts { get; }
        ICommentRepository Comments { get; }
        void Save();
    }
}
