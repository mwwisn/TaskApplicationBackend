using TaskAplication.Models;
using TaskAplication.Repository;

namespace TaskAplication.Services
{
    public class ToDoService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepo;
        private readonly IGenericRepository<ToDoItem> _toDoRepo;

        public ToDoService(
            IHttpContextAccessor httpContextAccessor,
            IUserRepository userRepo,
            IGenericRepository<ToDoItem> toDoRepo)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRepo = userRepo;
            _toDoRepo = toDoRepo;
        }
        public void AddToDoItem(string title, string description)
        {
            var username = _httpContextAccessor.HttpContext.User.Identity.Name;
            var user = _userRepo.GetByUsername(username);

            var item = new ToDoItem
            {
                Title = title,
                Description = description,
                IsCompleted = false,
                User = user.Username
            };

            _toDoRepo.Add(item);
        }
        public IEnumerable<ToDoItem> GetAllTasksForUser()
        {
            var username = _httpContextAccessor.HttpContext.User.Identity.Name;
            return _toDoRepo.GetAll().Where(x => x.User == username);
        }
    }
}