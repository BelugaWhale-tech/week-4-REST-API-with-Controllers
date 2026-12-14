
using TodoApi;
public class TodoService
{
    private List<Todo> todos = new List<Todo>();
    public TodoService()
    {
        todos.Add(new Todo
        {
            Id = 1,
            Title = "Tittel på gjøremål",
            Description = "Beskrivelse av gjøremål",
            IsCompleted = false, 
            CreatedAt = DateTime.Now
        });
        todos.Add(new Todo
        {
            Id = 2,
            Title = "TestPost 2",
            Description = "Beskrivelse av gjøremål 2",
            IsCompleted = false,
            CreatedAt = DateTime.Now
        });
        todos.Add(new Todo
        {
            Id = 3,
            Title = "testPost 3 ",
            Description = "Beskrivelse av gjøremål 3",
            IsCompleted = false,
            CreatedAt = DateTime.Now
        });
        
    }  
    public Task<List<Todo>> GetTodos() //metode for å returnere todos objekter?
    {
        return Task.FromResult(todos); 
    }

    public Task<Todo> AddTodo(CreateTodoRequest createTodoRequest)
    {
        Todo todo = new Todo
        {
            Title = createTodoRequest.Title,
            Description = createTodoRequest.Description,
            IsCompleted = false,
            CreatedAt = DateTime.Now,
            Id = todos.Count+ 1,
            
        };
        todos.Add(todo);
        return Task.FromResult(todo);
    }

    public Task<Todo?> GetTodoById(int todoID)
    {
        foreach(Todo getId in todos)
        {
            if(getId.Id == todoID)
            {
                return Task.FromResult<Todo?>(getId);
            }
        }

        return Task.FromResult<Todo?>(null);
    }

}
