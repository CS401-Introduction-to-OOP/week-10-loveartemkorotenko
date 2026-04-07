namespace ConsoleApp1;

public class GameEvent
{
    public int TurnNumber { get; set; }
    public required string Description { get; set; }
    public required string EventType { get; set; }
    public int StatDelta { get; set; }
}