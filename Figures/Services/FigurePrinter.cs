using Common.Output;
using Figures.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Figures.Services;

// Task 3: ფიგურის სახელის და ვიზუალური გამოსახულების გამოტანა.
// FigurePrinter თავად არ ირჩევს, სად დაწეროს — ორივე IOutput-ს
// კონსტრუქტორით იღებს (Constructor Injection).
public class FigurePrinter
{
    private readonly IOutput _nameOutput;
    private readonly IOutput _drawingOutput;

    public FigurePrinter(
        [FromKeyedServices(OutputKeys.Name)] IOutput nameOutput,
        [FromKeyedServices(OutputKeys.Details)] IOutput drawingOutput)
    {
        _nameOutput = nameOutput;
        _drawingOutput = drawingOutput;
    }

    public void PrintName(Figure figure) =>
        _nameOutput.WriteLine($"{figure.Name} ({figure.Size})");

    public void PrintDrawing(Figure figure)
    {
        _drawingOutput.WriteLine($"{figure.Name} ({figure.Size}):");
        _drawingOutput.WriteLine(figure.Draw());
        _drawingOutput.WriteLine(string.Empty);
    }

    public void Print(Figure figure)
    {
        PrintName(figure);
        PrintDrawing(figure);
    }
}
