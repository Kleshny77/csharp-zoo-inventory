namespace Models;

public abstract class Animal : IAlive, IInventory
{
    public string Name { get; set; }
    public int Number { get; set; }
    public abstract double Food { get; }
    public bool IsHealthy { get; set; } = false;
    public Animal(string name, int number)
    {
        Name = name;
        Number = number;
    }
} 