using Microsoft.AspNetCore.Mvc;

class Todo
{
    public int PostId {get; set;}
    public required string PostTitle {get; set;}
    public required string PostDescription {get; set;}
    public bool IsCompleted {get; set;}
    public DateTime CreatedAt {get;set;}
}