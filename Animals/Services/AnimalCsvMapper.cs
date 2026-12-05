using System.Globalization;
using Animals.Models;
using Common.Storage;

namespace Animals.Services;

// CSV სტრიქონი: Type;Name;Age;Extra
// Extra — მემკვიდრე კლასის საკუთარი ველი (Breed, IsIndoor, MilkPerDay, CanFly).
public class AnimalCsvMapper : ICsvMapper<Animal>
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public string Header => "Type;Name;Age;Extra";

    public string ToCsv(Animal item)
    {
        var extra = item switch
        {
            Dog d => d.Breed,
            Cat c => c.IsIndoor.ToString(),
            Cow c => c.MilkPerDay.ToString(Culture),
            Duck d => d.CanFly.ToString(),
            _ => string.Empty
        };

        return string.Join(';', item.Kind, item.Name, item.Age, extra);
    }

    public Animal FromCsv(string line)
    {
        var p = line.Split(';');
        var name = p[1];
        var age = int.Parse(p[2], Culture);

        return p[0] switch
        {
            "Dog" => new Dog(name, age, p[3]),
            "Cat" => new Cat(name, age, bool.Parse(p[3])),
            "Cow" => new Cow(name, age, double.Parse(p[3], Culture)),
            "Duck" => new Duck(name, age, bool.Parse(p[3])),
            _ => throw new FormatException("Unknown animal type: " + p[0])
        };
    }
}
