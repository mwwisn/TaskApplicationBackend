using TaskAplication.Models;

namespace TaskAplication.Repository
{
    public interface IUserRepository
    {
        User GetByUsername(string username);
        void Add(User user);
        IEnumerable<User> GetAll();
    }
}