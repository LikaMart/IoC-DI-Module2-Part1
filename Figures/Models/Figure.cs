using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Figures.Models;

// საბაზო კლასი. ყოველი ფიგურა ინახავს საკუთარ მონაცემებს (ზომები, სიმბოლო)
// და იცის, როგორ დაიხატოს ტექსტურად (Draw).
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Rectangle), "Rectangle")]
[JsonDerivedType(typeof(Square), "Square")]
[JsonDerivedType(typeof(Triangle), "Triangle")]
[JsonDerivedType(typeof(Circle), "Circle")]
[XmlInclude(typeof(Rectangle))]
[XmlInclude(typeof(Square))]
[XmlInclude(typeof(Triangle))]
[XmlInclude(typeof(Circle))]
public abstract class Figure
{
    // სიმბოლო, რომლითაც ფიგურა იხატება
    public string Symbol { get; set; } = "*";

    [JsonIgnore, XmlIgnore]
    public string Name => GetType().Name;

    // ზომების მოკლე აღწერა, მაგ. "6 x 3"
    [JsonIgnore, XmlIgnore]
    public string Size => DescribeSize();

    protected abstract string DescribeSize();

    public abstract string Draw();
}

public class Rectangle : Figure
{
    public int Width { get; set; }
    public int Height { get; set; }

    public Rectangle() { }
    public Rectangle(int width, int height, string symbol = "*")
    {
        Width = width;
        Height = height;
        Symbol = symbol;
    }

    protected override string DescribeSize() => $"{Width} x {Height}";

    public override string Draw()
    {
        var sb = new StringBuilder();
        for (var row = 0; row < Height; row++)
            sb.AppendLine(string.Concat(Enumerable.Repeat(Symbol + " ", Width)).TrimEnd());
        return sb.ToString().TrimEnd();
    }
}

public class Square : Figure
{
    public int Side { get; set; }

    public Square() { }
    public Square(int side, string symbol = "#")
    {
        Side = side;
        Symbol = symbol;
    }

    protected override string DescribeSize() => $"side {Side}";

    // კვადრატი იგივე მართკუთხედია ტოლი გვერდებით
    public override string Draw() => new Rectangle(Side, Side, Symbol).Draw();
}

public class Triangle : Figure
{
    public int Height { get; set; }

    public Triangle() { }
    public Triangle(int height, string symbol = "^")
    {
        Height = height;
        Symbol = symbol;
    }

    protected override string DescribeSize() => $"height {Height}";

    public override string Draw()
    {
        var sb = new StringBuilder();
        for (var row = 1; row <= Height; row++)
        {
            sb.Append(new string(' ', Height - row));
            sb.AppendLine(string.Concat(Enumerable.Repeat(Symbol + " ", row)).TrimEnd());
        }
        return sb.ToString().TrimEnd();
    }
}

public class Circle : Figure
{
    public int Radius { get; set; }

    public Circle() { }
    public Circle(int radius, string symbol = "o")
    {
        Radius = radius;
        Symbol = symbol;
    }

    protected override string DescribeSize() => $"radius {Radius}";

    public override string Draw()
    {
        var sb = new StringBuilder();
        for (var y = -Radius; y <= Radius; y++)
        {
            var line = new StringBuilder();
            for (var x = -Radius; x <= Radius; x++)
                line.Append(x * x + y * y <= Radius * Radius + Radius ? Symbol + " " : "  ");
            sb.AppendLine(line.ToString().TrimEnd());
        }
        return sb.ToString().TrimEnd();
    }
}
