using System.ComponentModel.DataAnnotations;

public class CreateTodoRequest
{ //required betyr at verdiene må oppgies når et CreateTodoRequest opprettes
    [Required]
    public required string Title {get; set;}
    [Required]
    public required string Description {get; set;}
}