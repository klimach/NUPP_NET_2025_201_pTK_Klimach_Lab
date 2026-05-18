using System.Collections;
using System.Collections.Concurrent;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using OnlineCourses.Common.Interfaces;

namespace OnlineCourses.Common.Services;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : IEntity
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

    private readonly ConcurrentDictionary<Guid, T> _storage = new();
    private readonly SemaphoreSlim _fileLock = new(1, 1);

    public string FilePath { get; }

    public CrudServiceAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("FilePath не може бути порожнім.", nameof(filePath));
        FilePath = filePath;
    }

    public Task<bool> CreateAsync(T element)
    {
        if (element is null)
            throw new ArgumentNullException(nameof(element));
        return Task.FromResult(_storage.TryAdd(element.Id, element));
    }

    public Task<T> ReadAsync(Guid id)
    {
        if (!_storage.TryGetValue(id, out var element))
            throw new KeyNotFoundException($"Елемент з Id={id} не знайдено.");
        return Task.FromResult(element);
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        IEnumerable<T> snapshot = _storage.Values.ToArray();
        return Task.FromResult(snapshot);
    }

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Номер сторінки має бути >= 1.");
        if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount), "Розмір сторінки має бути >= 1.");

        IEnumerable<T> snapshot = _storage.Values
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToArray();
        return Task.FromResult(snapshot);
    }

    public Task<bool> UpdateAsync(T element)
    {
        if (element is null)
            throw new ArgumentNullException(nameof(element));

        if (!_storage.TryGetValue(element.Id, out var existing))
            return Task.FromResult(false);

        return Task.FromResult(_storage.TryUpdate(element.Id, element, existing));
    }

    public Task<bool> RemoveAsync(T element)
    {
        if (element is null)
            throw new ArgumentNullException(nameof(element));
        return Task.FromResult(_storage.TryRemove(element.Id, out _));
    }

    public async Task<bool> SaveAsync()
    {
        await _fileLock.WaitAsync().ConfigureAwait(false);
        try
        {
            var snapshot = _storage.Values.ToList();
            await using var fs = File.Create(FilePath);
            await JsonSerializer.SerializeAsync(fs, snapshot, _saveOptions).ConfigureAwait(false);
            return true;
        }
        catch
        {
            return false;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task LoadAsync()
    {
        if (!File.Exists(FilePath))
            throw new FileNotFoundException($"Файл не знайдено: {FilePath}");

        await _fileLock.WaitAsync().ConfigureAwait(false);
        try
        {
            await using var fs = File.OpenRead(FilePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fs, _loadOptions).ConfigureAwait(false) ?? [];

            _storage.Clear();
            foreach (var item in items)
                _storage[item.Id] = item;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public IEnumerator<T> GetEnumerator() => _storage.Values.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
