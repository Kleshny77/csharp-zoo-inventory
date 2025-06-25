namespace Models;

public abstract class Thing : IInventory
{
    public string Name { get; set; }
    public int Number { get; set; }
    public Thing(string name, int number)
    {
        Name = name;
        Number = number;
    }
} 