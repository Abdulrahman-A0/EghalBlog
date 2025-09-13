namespace EghalBlog.Repository
{
    public interface IRepository<T> where T : class
    {
        void Add(T entity);
        void Delete(T entity);
        T GetById(int id);
        List<T> GetAll();
        void Update(T entity);

    }
}
