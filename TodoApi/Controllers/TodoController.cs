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

        return Ok(Array.Empty<Todo>());
    }
}