using EghalBlog.Models;

namespace EghalBlog.Repository.unitOfWork
{
    public interface IUnitOfWork
    {
        IRepository<Category> Categories { get; }
        IPostRepository Posts { get; }
        IRepository<Comment> Comments { get; }
        void Save();
    }
}
