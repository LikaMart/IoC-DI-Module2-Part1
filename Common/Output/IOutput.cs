namespace Common.Output;

// აბსტრაქცია: სად გამოვიტანოთ ტექსტი (ეკრანზე თუ ფაილში).
// კლასებმა, რომლებიც ტექსტს წერენ, არ იციან კონკრეტული რეალიზაცია -
// მას გარედან (DI container-იდან) იღებენ. ეს არის Inversion of Control.
public interface IOutput
{
    void WriteLine(string text);
}

// ტექსტის გამოტანა ეკრანზე.
public class ConsoleOutput : IOutput
{
    public void WriteLine(string text) => Console.WriteLine(text);
}

// ტექსტის გამოტანა ფაილში. პროგრამის ყოველი გაშვებისას ფაილი თავიდან
// იწერება, შემდეგ სტრიქონები ბოლოში ემატება.
public class FileOutput : IOutput
{
    public string FilePath { get; }

    public FileOutput(string filePath)
    {
        FilePath = filePath;

        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllText(FilePath, string.Empty);
    }

    public void WriteLine(string text) =>
        File.AppendAllText(FilePath, text + Environment.NewLine);
}

// Keyed services-ის გასაღებები: ერთი ინტერფეისი (IOutput) ორი დანიშნულებით
// არის დარეგისტრირებული - სახელისთვის და დეტალებისთვის (ხმა / ნახატი).
public static class OutputKeys
{
    public const string Name = "name";
    public const string Details = "details";
}

// კონფიგურაციიდან (appsettings.json) ქმნის საჭირო IOutput-ს.
// "Console" -> ეკრანი, ნებისმიერი სხვა მნიშვნელობა -> ფაილის გზა.
public static class OutputFactory
{
    public static IOutput Create(string? setting) =>
        string.IsNullOrWhiteSpace(setting) || setting.Equals("Console", StringComparison.OrdinalIgnoreCase)
            ? new ConsoleOutput()
            : new FileOutput(setting);
}
