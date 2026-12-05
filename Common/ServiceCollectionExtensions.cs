using Common.Output;
using Common.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace Common;

public static class ServiceCollectionExtensions
{
    // ორი IOutput-ის რეგისტრაცია გასაღებებით:
    //   "name"    — სად გამოჩნდეს სახელი
    //   "details" — სად გამოჩნდეს ხმა / ვიზუალური გამოსახულება
    public static IServiceCollection AddOutputs(
        this IServiceCollection services, string? nameOutput, string? detailsOutput)
    {
        services.AddKeyedSingleton<IOutput>(OutputKeys.Name, (_, _) => OutputFactory.Create(nameOutput));
        services.AddKeyedSingleton<IOutput>(OutputKeys.Details, (_, _) => OutputFactory.Create(detailsOutput));
        return services;
    }

    // ყველა ფორმატის რეგისტრაცია ერთი ინტერფეისით (IDataSerializer<T>).
    public static IServiceCollection AddFileStorage<T, TCsvMapper>(this IServiceCollection services)
        where TCsvMapper : class, ICsvMapper<T>
    {
        services.AddSingleton<ICsvMapper<T>, TCsvMapper>();
        services.AddSingleton<IDataSerializer<T>, JsonDataSerializer<T>>();
        services.AddSingleton<IDataSerializer<T>, XmlDataSerializer<T>>();
        services.AddSingleton<IDataSerializer<T>, CsvDataSerializer<T>>();
        services.AddSingleton<FileStorage<T>>();
        return services;
    }
}
