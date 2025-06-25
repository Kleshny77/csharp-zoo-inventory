using Models;
using System.Linq;

namespace Services;

public class ZooService : IZooService
{
    private readonly IVetClinic _vetClinic;
    private readonly List<Animal> _animals = new();
    public ZooService(IVetClinic vetClinic)
    {
        _vetClinic = vetClinic;
    }
    public void AddAnimal(string type, int number)
    {
        if (_animals.Any(a => a.Number == number))
        {
            Console.WriteLine("Животное с таким инвентарным номером уже существует.");
            return;
        }
        Animal animal = type switch
        {
            "1" => new Monkey(number),
            "2" => new Rabbit(number),
            "3" => new Tiger(number),
            "4" => new Wolf(number),
            _ => null
        };
        if (animal == null)
        {
            Console.WriteLine("Некорректный тип животного.");
            return;
        }
        if (_vetClinic.CheckHealth(animal))
        {
            _animals.Add(animal);
            Console.WriteLine($"Животное {animal.Name} принято в зоопарк.");
        }
        else
        {
            Console.WriteLine($"Животное {animal.Name} не прошло медосмотр.");
        }
    }
    public void PrintAllAnimals()
    {
        if (_animals.Count == 0)
        {
            Console.WriteLine("В зоопарке нет животных.");
            return;
        }
        foreach (var animal in _animals)
        {
            Console.WriteLine($"{animal.Name} (№{animal.Number}) - {animal.Food} кг еды/сутки, {(animal is Herbo ? "Травоядное" : "Хищник")}");
        }
    }
    public void PrintReport()
    {
        if (_animals.Count == 0)
        {
            Console.WriteLine("В зоопарке нет животных.");
            return;
        }
        Console.WriteLine($"Всего животных: {_animals.Count}");
        double totalFood = 0;
        foreach (var animal in _animals)
        {
            totalFood += animal.Food;
            Console.WriteLine($"{animal.Name} (№{animal.Number}) - {animal.Food} кг еды/сутки");
        }
        Console.WriteLine($"Суммарно требуется корма: {totalFood} кг/сутки");
    }
    public void PrintContactList()
    {
        var contactAnimals = _animals.Where(a => a is Herbo && a.Food <= 3).ToList();
        if (contactAnimals.Count == 0)
        {
            Console.WriteLine("Нет животных, подходящих для контактного зоопарка.");
            return;
        }
        foreach (var animal in contactAnimals)
        {
            Console.WriteLine($"{animal.Name} (№{animal.Number})");
        }
    }
} 