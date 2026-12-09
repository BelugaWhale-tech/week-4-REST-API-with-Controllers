using TodoApi;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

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
}