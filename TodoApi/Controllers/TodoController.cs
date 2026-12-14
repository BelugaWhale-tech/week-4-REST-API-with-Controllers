using TodoApi;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    [HttpGet]
    public  ActionResult<IEnumerable<Todo>> GetTodos()
    {
        return Ok(_todoService.GetTodos()); //retur setning, forrige setning returnerte bare en tom array/liste, denne henter Todo listen som vi opprettet og skal legge til flere Todos inni
        
    }
    private readonly TodoService _todoService;
    public TodoController(TodoService todoService)
    {
        _todoService = todoService;
    }
    [HttpPost]
    public ActionResult<Todo> AddTodo(CreateTodoRequest createTodoRequest)
    {
        var newTodo = _todoService.AddTodo(createTodoRequest);
        return CreatedAtAction (nameof(GetTodoByID), new{todoId = newTodo.Id}, newTodo);
    }
    [HttpGet("{todoId}")]
    public ActionResult<Todo> GetTodoByID(int todoId)
    {
        var foundTodoId = _todoService.GetTodoById(todoId);
        if( foundTodoId == null)
        {
            return NotFound();
        }
        return foundTodoId;
    }
}