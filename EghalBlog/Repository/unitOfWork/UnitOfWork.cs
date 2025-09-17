using EghalBlog.Data;
using EghalBlog.Models;

namespace EghalBlog.Repository.unitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext context;
        private IRepository<Category> _categories;
        private IPostRepository _posts;
        private ICommentRepository _comments;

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

        public IPostRepository Posts
        {
            get
            {
                if (_posts == null)
                {
                    return new PostRepository(context);
                }
                return _posts;
            }
        }

        public ICommentRepository Comments
        {
            get
            {
                if (_comments == null)
                {
                    return new CommentRepository(context);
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
