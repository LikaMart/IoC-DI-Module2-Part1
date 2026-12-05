using Animals;
using Animals.Models;
using Animals.Services;
using Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Composition Root — ერთადერთი ადგილი, სადაც ვწყვეტთ, რომელი რეალიზაცია
// გამოიყენება. დანარჩენი კლასები მხოლოდ ინტერფეისებს ითხოვენ.
var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();

// Task 1: სახელი და ხმა — ეკრანზე ან ფაილში (appsettings.json -> Output)
builder.Services.AddOutputs(
    builder.Configuration["Output:Name"],
    builder.Configuration["Output:Sound"]);

// Task 2: შენახვა / ჩატვირთვა JSON, XML და CSV ფორმატებში
builder.Services.AddFileStorage<Animal, AnimalCsvMapper>();

builder.Services.AddSingleton<AnimalPrinter>();
builder.Services.AddTransient<AnimalApp>();

using var host = builder.Build();
host.Services.GetRequiredService<AnimalApp>().Run();
