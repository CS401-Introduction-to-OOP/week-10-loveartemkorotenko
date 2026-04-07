

using System.Collections;
using ConsoleApp1;

public class Party : IEnumerable<Character>
{
    private readonly List<Character> _members = new List<Character>();
    
    public void Add(Character character)
    {
        _members.Add(character);
    }

    public IEnumerator<Character> GetEnumerator()
    {
        return _members.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IEnumerable<Character> GetActiveCharacters()
    {
        foreach (var character in _members)
        {
            if (character.IsActive)
            {
                yield return character;
            }
        }
    }
    public IEnumerable<Character> GetWoundedCharacters(int maxHealth)
    {
        foreach (var character in _members)
        {
            if (character.Health < maxHealth)
            {
                yield return character;
            }
        }
    }
}