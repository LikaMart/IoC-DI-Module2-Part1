namespace Common.Storage;

// მასივის შენახვა ფაილში და ჩატვირთვა ფაილიდან.
// FileStorage-მა არ იცის, რომელი ფორმატები არსებობს: container-იდან იღებს
// ყველა დარეგისტრირებულ IDataSerializer<T>-ს და ფაილის გაფართოების მიხედვით
// ირჩევს საჭიროს. ახალი ფორმატისთვის საკმარისია ახალი კლასის რეგისტრაცია.
public class FileStorage<T>
{
    private readonly IEnumerable<IDataSerializer<T>> _serializers;

    public FileStorage(IEnumerable<IDataSerializer<T>> serializers) => _serializers = serializers;

    public IEnumerable<IDataSerializer<T>> Formats => _serializers;

    public void Save(IEnumerable<T> items, string filePath) =>
        GetSerializer(filePath).Save(items, filePath);

    public List<T> Load(string filePath) =>
        GetSerializer(filePath).Load(filePath);

    private IDataSerializer<T> GetSerializer(string filePath)
    {
        var extension = Path.GetExtension(filePath);
        return _serializers.FirstOrDefault(s =>
                   s.FileExtension.Equals(extension, StringComparison.OrdinalIgnoreCase))
               ?? throw new NotSupportedException("Unsupported file format: " + extension);
    }
}
