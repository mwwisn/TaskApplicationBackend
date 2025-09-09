using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskAplication.Data;
using TaskAplication.Models;
using TaskAplication.Repository;
using TaskAplication.Services;
namespace TaskAplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ToDoService _toDoService;
        //private readonly ITodoItemRepository _repository;
        private IGenericRepository<ToDoItem> _repository;
        public TasksController(IGenericRepository<ToDoItem> repository, ToDoService toDoService)
        {
            _repository = repository;
            _toDoService = toDoService;
        }
        //Get api/tasks
        [Authorize]
        [HttpGet]
        public ActionResult<IEnumerable<ToDoItem>> Get()
        {
            return Ok(_toDoService.GetAllTasksForUser());
        }

        //Get/api/tasks/1
        [Authorize]
        [HttpGet("{id}")]

        public ActionResult<ToDoItem> Get(int id)
        {
            var todoItem = _repository.GetById(id);
            if(todoItem == null)
            {
                return NotFound();
            }
            return Ok(todoItem);
        }

        //Post api/tasks
        [Authorize]
        [HttpPost]
        public IActionResult Add([FromBody] Dto.ToDoItemCreateDto dto)
        {
            _toDoService.AddToDoItem(dto.Title, dto.Description);
            return Ok();

        }

        //Put api/tasks/1
        [Authorize]
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] ToDoItem todoItem)
        {
            _repository.Update(todoItem);

            return NoContent();
        }

        //DELETE api/tasks/1
        [Authorize]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _repository.Delete(id);

            return NoContent();
        }
    }
}
