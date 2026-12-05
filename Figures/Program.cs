using Common;
using Figures;
using Figures.Models;
using Figures.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Composition Root — აქ ვწყვეტთ, რომელი რეალიზაცია გამოიყენება.
var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();

// Task 3: სახელი და ნახატი — ეკრანზე ან ფაილში (appsettings.json -> Output)
builder.Services.AddOutputs(
    builder.Configuration["Output:Name"],
    builder.Configuration["Output:Drawing"]);

// Task 4: შენახვა / ჩატვირთვა JSON, XML და CSV ფორმატებში
builder.Services.AddFileStorage<Figure, FigureCsvMapper>();

builder.Services.AddSingleton<FigurePrinter>();
builder.Services.AddTransient<FigureApp>();

using var host = builder.Build();
host.Services.GetRequiredService<FigureApp>().Run();
