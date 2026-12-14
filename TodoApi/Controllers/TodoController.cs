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
    public  async Task<ActionResult<IEnumerable<Todo>>> GetTodos()
    {
        var todoListAsync =await (_todoService.GetTodos()); //retur setning, forrige setning returnerte bare en tom array/liste, denne henter Todo listen som vi opprettet og skal legge til flere Todos inni
        return Ok(todoListAsync);
    }
    private readonly TodoService _todoService;
    public TodoController(TodoService todoService)
    {
        _todoService = todoService;
    }
    [HttpPost]
    public async Task<ActionResult<Todo>> AddTodo(CreateTodoRequest createTodoRequest)
    {
        var newTodo = await _todoService.AddTodo(createTodoRequest);
        return CreatedAtAction (nameof(GetTodoByID), new{todoId = newTodo.Id}, newTodo);
    }
    [HttpGet("{todoId}")]
    public async Task<ActionResult<Todo>> GetTodoByID(int todoId)
    {
        var foundTodoId = await (_todoService.GetTodoById(todoId));
        if( foundTodoId == null)
        {
            return NotFound();
        }
        return foundTodoId;
    }
}