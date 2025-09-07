using EghalBlog.Data;
using EghalBlog.Models;

namespace EghalBlog.Repository.unitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext context;

        public UnitOfWork(AppDbContext _context)
        {
            context = _context;
        }
        public IRepository<Category> Categories
        {
            get
            {
                if (Categories == null)
                {
                    return new Repository<Category>(context);
                }
                return Categories;
            }
        }

        public IRepository<Post> Posts
        {
            get
            {
                if (Posts == null)
                {
                    return new Repository<Post>(context);
                }
                return Posts;
            }
        }

        public IRepository<Comment> Comments
        {
            get
            {
                if (Comments == null)
                {
                    return new Repository<Comment>(context);
                }
                return Comments;
            }
        }

        public void Save()
        {
            context.SaveChanges();
        }
    }
}
