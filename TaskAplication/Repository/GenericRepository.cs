using Microsoft.EntityFrameworkCore;
using TaskAplication.Data;

namespace TaskAplication.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly DbContext _dbcontext;
        protected DbSet<T> _dbSet;
        public GenericRepository(DbContext dbContext)
        {
            _dbcontext = dbContext;
            _dbSet = _dbcontext.Set<T>();
        }
        public void Add(T entity)
        {
            _dbSet.Attach(entity);
            _dbcontext.SaveChanges();
        }
        public void Delete(int id)
        {
            var entity = _dbSet.Find(id);
            if(entity != null)
            {
                _dbSet.Remove(entity);
                _dbcontext.SaveChanges();
            }
        }
        public IEnumerable<T> GetAll() => _dbSet.ToList();

        public T GetById(int id) => _dbSet.Find(id);

        public void Update(T entity)
        {
            _dbSet.Attach(entity);
            _dbcontext.Entry(entity).State = EntityState.Modified;
            _dbcontext.SaveChanges();
        }

    }
}
