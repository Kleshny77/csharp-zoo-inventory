namespace Models;

public class Tiger : Predator
{
    public Tiger(int number) : base("Тигр", number) { }
    public override double Food => 7.0;
} 