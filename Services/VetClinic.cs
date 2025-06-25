using Models;

namespace Services;

public class VetClinic : IVetClinic
{
    public bool CheckHealth(Animal animal)
    {
        var rnd = new Random();
        animal.IsHealthy = rnd.NextDouble() < 0.9;
        return animal.IsHealthy;
    }
} 