using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using OnlineCourses.Common.Interfaces;

namespace OnlineCourses.Common.Services;

public class CrudService<T> : ICrudService<T> where T : IEntity
{
    private static readonly JsonSerializerOptions _saveOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private static readonly JsonSerializerOptions _loadOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly Dictionary<Guid, T> _storage = new();

    public void Create(T element)
    {
        if (_storage.ContainsKey(element.Id))
            throw new InvalidOperationException($"Елемент з Id={element.Id} вже існує.");
        _storage[element.Id] = element;
    }

    public T Read(Guid id)
    {
        if (!_storage.TryGetValue(id, out var element))
            throw new KeyNotFoundException($"Елемент з Id={id} не знайдено.");
        return element;
    }

    public IEnumerable<T> ReadAll() => _storage.Values;

    public void Update(T element)
    {
        if (!_storage.ContainsKey(element.Id))
            throw new KeyNotFoundException($"Елемент з Id={element.Id} не знайдено для оновлення.");
        _storage[element.Id] = element;
    }

    public void Remove(T element)
    {
        if (!_storage.Remove(element.Id))
            throw new KeyNotFoundException($"Елемент з Id={element.Id} не знайдено для видалення.");
    }

    public void Save(string filePath)
    {
        var json = JsonSerializer.Serialize(_storage.Values.ToList(), _saveOptions);
        File.WriteAllText(filePath, json);
    }

    public void Load(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не знайдено: {filePath}");

        var json = File.ReadAllText(filePath);
        var items = JsonSerializer.Deserialize<List<T>>(json, _loadOptions) ?? [];

        _storage.Clear();
        foreach (var item in items)
            _storage[item.Id] = item;
    }
}
