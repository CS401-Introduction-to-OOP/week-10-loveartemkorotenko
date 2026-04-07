using System.Collections;

namespace ConsoleApp1;

public class EventLog : IEnumerable<GameEvent>
{
    private readonly List<GameEvent> _events = new List<GameEvent>();
    
    public void Add(GameEvent gameEvent)
    {
        _events.Add(gameEvent);
    }

    public IEnumerator<GameEvent> GetEnumerator()
    {
        return _events.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    public IEnumerable<GameEvent> GetEventsByType(string eventType)
    {
        foreach (var gameEvent in _events)
        {
            if (gameEvent.EventType.Equals(eventType, StringComparison.OrdinalIgnoreCase))
            {
                yield return gameEvent;
            }
        }
    }
}