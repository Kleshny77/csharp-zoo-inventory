namespace Services;

public interface IZooService
{
    void AddAnimal(string type, int number);
    void PrintAllAnimals();
    void PrintReport();
    void PrintContactList();
} 