namespace ConsoleApp1;

public class Character
{
    public required string Name { get; set; } 
    public required string Role { get; set; } 
    public int Level { get; set; } 
    public int Health { get; set; }
    public int Gold { get; set; } 
    public bool IsActive { get; set; }
    
    public Character() 
    { 
    }
    
    public Character(string name, string role, int level, int health, int gold, bool isActive)
    {
        Name = name;
        Role = role;
        Level = level;
        Health = health;
        Gold = gold;
        IsActive = isActive;
    }
}