namespace Models;

public class Rabbit : Herbo
{
    public Rabbit(int number) : base("Кролик", number) { }
    public override double Food => 0.5;
} 