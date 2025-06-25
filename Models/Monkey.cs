namespace Models;

public class Monkey : Herbo
{
    public Monkey(int number) : base("Обезьяна", number) { }
    public override double Food => 3.0;
} 