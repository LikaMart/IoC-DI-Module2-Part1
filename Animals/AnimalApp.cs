using Animals.Models;
using Animals.Services;
using Common.Storage;
using Microsoft.Extensions.Configuration;

namespace Animals;

// პროგრამის ლოგიკა. ყველა დამოკიდებულება კონსტრუქტორით შემოდის.
public class AnimalApp
{
    private readonly AnimalPrinter _printer;
    private readonly FileStorage<Animal> _storage;
    private readonly string _dataFolder;

    public AnimalApp(AnimalPrinter printer, FileStorage<Animal> storage, IConfiguration configuration)
    {
        _printer = printer;
        _storage = storage;
        _dataFolder = configuration["DataFolder"] ?? "data";
    }

    public void Run()
    {
        Animal[] animals =
        {
            new Dog("Rex", 4, "German Shepherd"),
            new Cat("Murka", 2, true),
            new Cow("Burenka", 6, 18.5),
            new Duck("Donald", 1, true)
        };

        // ---------- Task 1 ----------
        Console.WriteLine("===== Task 1: animal names and sounds =====");
        foreach (var animal in animals)
            _printer.Print(animal);

        // ---------- Task 2 ----------
        Console.WriteLine();
        Console.WriteLine("===== Task 2: save to file / load from file =====");
        Directory.CreateDirectory(_dataFolder);

        foreach (var format in _storage.Formats)
        {
            var path = Path.Combine(_dataFolder, "animals" + format.FileExtension);

            _storage.Save(animals, path);
            var loaded = _storage.Load(path);

            Console.WriteLine();
            Console.WriteLine($"--- {format.FormatName}: saved {animals.Length}, loaded {loaded.Count} from {path}");
            foreach (var animal in loaded)
                _printer.Print(animal);
        }
    }
}
