using Microsoft.Extensions.DependencyInjection;
using Services;

var services = new ServiceCollection();
services.AddSingleton<IVetClinic, VetClinic>();
services.AddSingleton<IZooService, ZooService>();
var provider = services.BuildServiceProvider();
var zooService = provider.GetRequiredService<IZooService>();

while (true)
{
    Console.WriteLine("1. Добавить животное\n2. Показать всех животных\n3. Показать отчёт по корму\n4. Список для контактного зоопарка\n5. Выход");
    var input = Console.ReadLine();
    if (input == "1")
    {
        Console.WriteLine("Выберите тип: 1 - Обезьяна, 2 - Кролик, 3 - Тигр, 4 - Волк");
        var type = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(type) || !(new[] {"1","2","3","4"}.Contains(type)))
        {
            Console.WriteLine("Некорректный выбор типа животного.");
            continue;
        }
        Console.WriteLine("Введите инвентарный номер:");
        if (!int.TryParse(Console.ReadLine(), out int number) || number <= 0)
        {
            Console.WriteLine("Некорректный номер.");
            continue;
        }
        zooService.AddAnimal(type, number);
    }
    else if (input == "2")
    {
        zooService.PrintAllAnimals();
    }
    else if (input == "3")
    {
        zooService.PrintReport();
    }
    else if (input == "4")
    {
        zooService.PrintContactList();
    }
    else if (input == "5")
    {
        break;
    }
    else
    {
        Console.WriteLine("Некорректный выбор. Попробуйте снова.");
    }
}
