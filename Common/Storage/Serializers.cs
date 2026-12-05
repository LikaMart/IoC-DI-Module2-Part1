using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Xml.Serialization;

namespace Common.Storage;

// ერთი ფორმატის (JSON, XML, CSV ...) შენახვა / ჩატვირთვა.
public interface IDataSerializer<T>
{
    string FormatName { get; }
    string FileExtension { get; }

    void Save(IEnumerable<T> items, string filePath);
    List<T> Load(string filePath);
}

// JSON ფორმატი. მემკვიდრე კლასის ტიპი ინახება "type" ველში
// ([JsonPolymorphic] / [JsonDerivedType] ატრიბუტები საბაზო კლასზე).
public class JsonDataSerializer<T> : IDataSerializer<T>
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    public string FormatName => "JSON";
    public string FileExtension => ".json";

    public void Save(IEnumerable<T> items, string filePath) =>
        File.WriteAllText(filePath, JsonSerializer.Serialize(items.ToList(), Options));

    public List<T> Load(string filePath) =>
        JsonSerializer.Deserialize<List<T>>(File.ReadAllText(filePath), Options) ?? new List<T>();
}

// XML ფორმატი. მემკვიდრე კლასები აღწერილია [XmlInclude] ატრიბუტით საბაზო კლასზე.
public class XmlDataSerializer<T> : IDataSerializer<T>
{
    private readonly XmlSerializer _serializer = new(typeof(List<T>));

    public string FormatName => "XML";
    public string FileExtension => ".xml";

    public void Save(IEnumerable<T> items, string filePath)
    {
        using var stream = File.Create(filePath);
        _serializer.Serialize(stream, items.ToList());
    }

    public List<T> Load(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        return (List<T>?)_serializer.Deserialize(stream) ?? new List<T>();
    }
}

// CSV-ში ობიექტის ერთ სტრიქონად გადაყვანა და პირიქით.
// თითოეული იერარქია (ცხოველები, ფიგურები) საკუთარ რეალიზაციას აწვდის.
public interface ICsvMapper<T>
{
    string Header { get; }
    string ToCsv(T item);
    T FromCsv(string line);
}

// CSV ფორმატი. სვეტებს ICsvMapper<T> განსაზღვრავს, რომელიც
// კონსტრუქტორით შემოდის (Constructor Injection).
public class CsvDataSerializer<T> : IDataSerializer<T>
{
    private readonly ICsvMapper<T> _mapper;

    public CsvDataSerializer(ICsvMapper<T> mapper) => _mapper = mapper;

    public string FormatName => "CSV";
    public string FileExtension => ".csv";

    public void Save(IEnumerable<T> items, string filePath)
    {
        var lines = new List<string> { _mapper.Header };
        lines.AddRange(items.Select(_mapper.ToCsv));
        File.WriteAllLines(filePath, lines);
    }

    public List<T> Load(string filePath) =>
        File.ReadAllLines(filePath)
            .Skip(1) // სათაურის სტრიქონი
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(_mapper.FromCsv)
            .ToList();
}
