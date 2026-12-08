

class Todo
{
    public int TodoID {get; set;}
    public required string TodoTitle {get; set;}
    public required string TodoDescription {get; set;}
    public bool TodoIsComplete {get; set;}
    public DateTime TodoCreatedAt {get;set;}
}