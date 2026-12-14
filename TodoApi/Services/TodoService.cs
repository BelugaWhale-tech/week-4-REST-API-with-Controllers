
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
        
    }  
    public List<Todo> GetTodos() //metode for å returnere todos objekter?
    {
        return todos; 
    }

    public Todo AddTodo(CreateTodoRequest createTodoRequest)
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
        return todo;
    }

    public Todo? GetTodoById(int todoID)
    {
        foreach(Todo getId in todos)
        {
            if(getId.Id == todoID)
            {
                return getId;
            }
        }

        return null;
    }

}
