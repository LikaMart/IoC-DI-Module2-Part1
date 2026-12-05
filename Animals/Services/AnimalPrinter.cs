using Animals.Models;
using Common.Output;
using Microsoft.Extensions.DependencyInjection;

namespace Animals.Services;

// Task 1: ცხოველის სახელის და ხმის გამოტანა.
// AnimalPrinter თავად არ ირჩევს, სად დაწეროს (ეკრანზე თუ ფაილში) —
// ორივე IOutput-ს კონსტრუქტორით იღებს (Constructor Injection).
// რომელი რეალიზაცია მოვა, ამას Program.cs / appsettings.json წყვეტს.
public class AnimalPrinter
{
    private readonly IOutput _nameOutput;
    private readonly IOutput _soundOutput;

    public AnimalPrinter(
        [FromKeyedServices(OutputKeys.Name)] IOutput nameOutput,
        [FromKeyedServices(OutputKeys.Details)] IOutput soundOutput)
    {
        _nameOutput = nameOutput;
        _soundOutput = soundOutput;
    }

    public void PrintName(Animal animal) =>
        _nameOutput.WriteLine($"{animal.Kind}: {animal.Name} ({animal.Age} years)");

    public void PrintSound(Animal animal) =>
        _soundOutput.WriteLine($"{animal.Kind} {animal.Name} says: {animal.Sound}");

    public void Print(Animal animal)
    {
        PrintName(animal);
        PrintSound(animal);
    }
}
