using EghalBlog.Models;

namespace EghalBlog.Repository.unitOfWork
{
    public interface IUnitOfWork
    {
        IRepository<Category> Categories { get; }
        IRepository<Post> Posts { get; }
        IRepository<Comment> Comments { get; }
        void Save();
    }
}
