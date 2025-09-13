using EghalBlog.Data;
using EghalBlog.Models;

namespace EghalBlog.Repository.unitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext context;
        private IRepository<Category> _categories;
        private IRepository<Post> _posts;
        private IRepository<Comment> _comments;

        public UnitOfWork(AppDbContext _context)
        {
            context = _context;
        }
        public IRepository<Category> Categories
        {
            get
            {
                if (_categories == null)
                {
                    return new Repository<Category>(context);
                }
                return _categories;
            }
        }

        public IRepository<Post> Posts
        {
            get
            {
                if (_posts == null)
                {
                    return new Repository<Post>(context);
                }
                return _posts;
            }
        }

        public IRepository<Comment> Comments
        {
            get
            {
                if (_comments == null)
                {
                    return new Repository<Comment>(context);
                }
                return _comments;
            }
        }

        public void Save()
        {
            context.SaveChanges();
        }
    }
}
