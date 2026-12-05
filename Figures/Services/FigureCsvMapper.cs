using System.Globalization;
using Common.Storage;
using Figures.Models;

namespace Figures.Services;

// CSV სტრიქონი: Type;Symbol;A;B
// A, B — ფიგურის ზომები (Rectangle: Width;Height, დანარჩენებს მხოლოდ A აქვთ).
public class FigureCsvMapper : ICsvMapper<Figure>
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public string Header => "Type;Symbol;A;B";

    public string ToCsv(Figure item) => item switch
    {
        Rectangle r => string.Join(';', r.Name, r.Symbol, r.Width, r.Height),
        Square s => string.Join(';', s.Name, s.Symbol, s.Side, ""),
        Triangle t => string.Join(';', t.Name, t.Symbol, t.Height, ""),
        Circle c => string.Join(';', c.Name, c.Symbol, c.Radius, ""),
        _ => throw new NotSupportedException(item.GetType().Name)
    };

    public Figure FromCsv(string line)
    {
        var p = line.Split(';');
        var symbol = p[1];
        var a = int.Parse(p[2], Culture);

        return p[0] switch
        {
            "Rectangle" => new Rectangle(a, int.Parse(p[3], Culture), symbol),
            "Square" => new Square(a, symbol),
            "Triangle" => new Triangle(a, symbol),
            "Circle" => new Circle(a, symbol),
            _ => throw new FormatException("Unknown figure type: " + p[0])
        };
    }
}
