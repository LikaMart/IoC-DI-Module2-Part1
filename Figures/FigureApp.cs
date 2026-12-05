using Common.Storage;
using Figures.Models;
using Figures.Services;
using Microsoft.Extensions.Configuration;

namespace Figures;

// პროგრამის ლოგიკა. ყველა დამოკიდებულება კონსტრუქტორით შემოდის.
public class FigureApp
{
    private readonly FigurePrinter _printer;
    private readonly FileStorage<Figure> _storage;
    private readonly string _dataFolder;

    public FigureApp(FigurePrinter printer, FileStorage<Figure> storage, IConfiguration configuration)
    {
        _printer = printer;
        _storage = storage;
        _dataFolder = configuration["DataFolder"] ?? "data";
    }

    public void Run()
    {
        Figure[] figures =
        {
            new Rectangle(6, 3),
            new Square(4),
            new Triangle(4),
            new Circle(3)
        };

        // ---------- Task 3 ----------
        Console.WriteLine("===== Task 3: figure names and drawings =====");
        foreach (var figure in figures)
            _printer.Print(figure);

        // ---------- Task 4 ----------
        Console.WriteLine();
        Console.WriteLine("===== Task 4: save to file / load from file =====");
        Directory.CreateDirectory(_dataFolder);

        foreach (var format in _storage.Formats)
        {
            var path = Path.Combine(_dataFolder, "figures" + format.FileExtension);

            _storage.Save(figures, path);
            var loaded = _storage.Load(path);

            Console.WriteLine();
            Console.WriteLine($"--- {format.FormatName}: saved {figures.Length}, loaded {loaded.Count} from {path}");
            foreach (var figure in loaded)
                _printer.Print(figure);
        }
    }
}
