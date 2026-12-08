

public class Todo
{
    public int Id {get; set;}
    public required string Title {get; set;}
    public required string Description {get; set;}
    public bool IsCompleted {get; set;}
    public DateTime CreatedAt {get;set;} // senere sørge for at opprettelses tidspunktet settes når gjøremålet lages. nå får den standard verdi. 
}