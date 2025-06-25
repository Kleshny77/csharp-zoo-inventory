namespace Models;

public class Wolf : Predator
{
    public Wolf(int number) : base("Волк", number) { }
    public override double Food => 5.0;
} 