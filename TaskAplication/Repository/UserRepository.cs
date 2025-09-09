using TaskAplication.Data;
using TaskAplication.Models;

namespace TaskAplication.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDbbContext _userDbbContext;

        public UserRepository(UserDbbContext userDbbContext)
        {
            _userDbbContext = userDbbContext;
        }

        public User GetByUsername(string username)
        {
            return _userDbbContext.Users.FirstOrDefault(x => x.Username == username);
        }
        public void Add(User user)
        {
            _userDbbContext.Users.Add(user);
            _userDbbContext.SaveChanges();
        }
        public IEnumerable<User> GetAll()
        {
            return _userDbbContext.Users.ToList();
        }
    }
}
