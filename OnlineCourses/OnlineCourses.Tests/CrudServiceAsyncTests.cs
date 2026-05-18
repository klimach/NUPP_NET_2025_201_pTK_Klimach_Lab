using OnlineCourses.Common.Entities;
using OnlineCourses.Common.Services;

namespace OnlineCourses.Tests;

public class CrudServiceAsyncTests : IDisposable
{
    private readonly string _filePath;

    public CrudServiceAsyncTests()
    {
        _filePath = Path.Combine(Path.GetTempPath(), $"crud-tests-{Guid.NewGuid():N}.json");
    }

    public void Dispose()
    {
        if (File.Exists(_filePath))
            File.Delete(_filePath);
    }

    private CrudServiceAsync<Student> NewService() => new(_filePath);

    // ----------------- Конструктор -----------------

    [Fact]
    public void Ctor_NullOrEmptyFilePath_Throws()
    {
        Assert.Throws<ArgumentException>(() => new CrudServiceAsync<Student>(""));
        Assert.Throws<ArgumentException>(() => new CrudServiceAsync<Student>("   "));
        Assert.Throws<ArgumentException>(() => new CrudServiceAsync<Student>(null!));
    }

    [Fact]
    public void Ctor_StoresFilePath()
    {
        var svc = NewService();
        Assert.Equal(_filePath, svc.FilePath);
    }

    // ----------------- CreateAsync -----------------

    [Fact]
    public async Task CreateAsync_NewElement_ReturnsTrueAndStores()
    {
        var svc = NewService();
        var s = Student.CreateNew();

        var created = await svc.CreateAsync(s);

        Assert.True(created);
        var read = await svc.ReadAsync(s.Id);
        Assert.Same(s, read);
    }

    [Fact]
    public async Task CreateAsync_DuplicateId_ReturnsFalse()
    {
        var svc = NewService();
        var s = Student.CreateNew();

        Assert.True(await svc.CreateAsync(s));
        Assert.False(await svc.CreateAsync(s));
    }

    [Fact]
    public async Task CreateAsync_Null_Throws()
    {
        var svc = NewService();
        await Assert.ThrowsAsync<ArgumentNullException>(() => svc.CreateAsync(null!));
    }

    // ----------------- ReadAsync -----------------

    [Fact]
    public async Task ReadAsync_MissingId_ThrowsKeyNotFound()
    {
        var svc = NewService();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => svc.ReadAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task ReadAllAsync_EmptyService_ReturnsEmpty()
    {
        var svc = NewService();
        var all = await svc.ReadAllAsync();
        Assert.Empty(all);
    }

    [Fact]
    public async Task ReadAllAsync_ReturnsAllStored()
    {
        var svc = NewService();
        var items = Enumerable.Range(0, 5).Select(_ => Student.CreateNew()).ToList();
        foreach (var s in items) await svc.CreateAsync(s);

        var all = (await svc.ReadAllAsync()).ToList();

        Assert.Equal(items.Count, all.Count);
        Assert.Equal(items.Select(i => i.Id).OrderBy(g => g),
                     all.Select(i => i.Id).OrderBy(g => g));
    }

    [Fact]
    public async Task ReadAllAsync_ReturnsSnapshot_NotLiveView()
    {
        var svc = NewService();
        await svc.CreateAsync(Student.CreateNew());

        var snapshot = await svc.ReadAllAsync();
        await svc.CreateAsync(Student.CreateNew());

        Assert.Single(snapshot);
    }

    // ----------------- Пагінація -----------------

    [Fact]
    public async Task ReadAllAsync_Pagination_ReturnsCorrectPage()
    {
        var svc = NewService();
        for (int i = 0; i < 25; i++) await svc.CreateAsync(Student.CreateNew());

        var page1 = (await svc.ReadAllAsync(page: 1, amount: 10)).ToList();
        var page2 = (await svc.ReadAllAsync(page: 2, amount: 10)).ToList();
        var page3 = (await svc.ReadAllAsync(page: 3, amount: 10)).ToList();

        Assert.Equal(10, page1.Count);
        Assert.Equal(10, page2.Count);
        Assert.Equal(5, page3.Count);

        var union = page1.Concat(page2).Concat(page3).Select(s => s.Id).ToHashSet();
        Assert.Equal(25, union.Count);
    }

    [Fact]
    public async Task ReadAllAsync_Pagination_PageBeyondRange_ReturnsEmpty()
    {
        var svc = NewService();
        for (int i = 0; i < 5; i++) await svc.CreateAsync(Student.CreateNew());

        var page = await svc.ReadAllAsync(page: 99, amount: 10);
        Assert.Empty(page);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -5)]
    public async Task ReadAllAsync_Pagination_InvalidArgs_Throws(int page, int amount)
    {
        var svc = NewService();
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => svc.ReadAllAsync(page, amount));
    }

    // ----------------- UpdateAsync -----------------

    [Fact]
    public async Task UpdateAsync_ExistingElement_ReturnsTrueAndUpdates()
    {
        var svc = NewService();
        var s = Student.CreateNew();
        await svc.CreateAsync(s);

        s.Age = 99;
        var updated = await svc.UpdateAsync(s);

        Assert.True(updated);
        var read = await svc.ReadAsync(s.Id);
        Assert.Equal(99, read.Age);
    }

    [Fact]
    public async Task UpdateAsync_MissingElement_ReturnsFalse()
    {
        var svc = NewService();
        var s = Student.CreateNew();

        var updated = await svc.UpdateAsync(s);
        Assert.False(updated);
    }

    [Fact]
    public async Task UpdateAsync_Null_Throws()
    {
        var svc = NewService();
        await Assert.ThrowsAsync<ArgumentNullException>(() => svc.UpdateAsync(null!));
    }

    // ----------------- RemoveAsync -----------------

    [Fact]
    public async Task RemoveAsync_ExistingElement_ReturnsTrueAndRemoves()
    {
        var svc = NewService();
        var s = Student.CreateNew();
        await svc.CreateAsync(s);

        var removed = await svc.RemoveAsync(s);

        Assert.True(removed);
        Assert.Empty(await svc.ReadAllAsync());
        await Assert.ThrowsAsync<KeyNotFoundException>(() => svc.ReadAsync(s.Id));
    }

    [Fact]
    public async Task RemoveAsync_MissingElement_ReturnsFalse()
    {
        var svc = NewService();
        var s = Student.CreateNew();

        var removed = await svc.RemoveAsync(s);
        Assert.False(removed);
    }

    [Fact]
    public async Task RemoveAsync_Null_Throws()
    {
        var svc = NewService();
        await Assert.ThrowsAsync<ArgumentNullException>(() => svc.RemoveAsync(null!));
    }

    // ----------------- IEnumerable<T> -----------------

    [Fact]
    public async Task Enumeration_IteratesAllStoredElements()
    {
        var svc = NewService();
        var ids = new HashSet<Guid>();
        for (int i = 0; i < 7; i++)
        {
            var s = Student.CreateNew();
            ids.Add(s.Id);
            await svc.CreateAsync(s);
        }

        var seen = svc.Select(s => s.Id).ToHashSet();

        Assert.Equal(ids, seen);
    }

    [Fact]
    public async Task Enumeration_CanBeUsedInForeach()
    {
        var svc = NewService();
        await svc.CreateAsync(Student.CreateNew());
        await svc.CreateAsync(Student.CreateNew());

        int count = 0;
        foreach (var _ in svc) count++;

        Assert.Equal(2, count);
    }

    // ----------------- SaveAsync / LoadAsync -----------------

    [Fact]
    public async Task SaveAsync_WritesFile_AndLoadAsync_RestoresContent()
    {
        var svc = NewService();
        var s1 = Student.CreateNew();
        var s2 = Student.CreateNew();
        await svc.CreateAsync(s1);
        await svc.CreateAsync(s2);

        var saved = await svc.SaveAsync();

        Assert.True(saved);
        Assert.True(File.Exists(_filePath));
        Assert.NotEmpty(await File.ReadAllTextAsync(_filePath));

        var restored = new CrudServiceAsync<Student>(_filePath);
        await restored.LoadAsync();

        var all = (await restored.ReadAllAsync()).ToList();
        Assert.Equal(2, all.Count);
        Assert.Contains(all, x => x.Id == s1.Id && x.FirstName == s1.FirstName);
        Assert.Contains(all, x => x.Id == s2.Id && x.FirstName == s2.FirstName);
    }

    [Fact]
    public async Task SaveAsync_EmptyStorage_WritesEmptyJsonArray()
    {
        var svc = NewService();
        var saved = await svc.SaveAsync();

        Assert.True(saved);
        var content = (await File.ReadAllTextAsync(_filePath)).Trim();
        Assert.Equal("[]", content);
    }

    [Fact]
    public async Task LoadAsync_MissingFile_Throws()
    {
        var svc = NewService();
        await Assert.ThrowsAsync<FileNotFoundException>(() => svc.LoadAsync());
    }

    [Fact]
    public async Task LoadAsync_ReplacesExistingContent()
    {
        var first = new CrudServiceAsync<Student>(_filePath);
        var saved = Student.CreateNew();
        await first.CreateAsync(saved);
        await first.SaveAsync();

        var second = new CrudServiceAsync<Student>(_filePath);
        await second.CreateAsync(Student.CreateNew()); // зайвий — має зникнути
        await second.CreateAsync(Student.CreateNew());

        await second.LoadAsync();

        var all = (await second.ReadAllAsync()).ToList();
        Assert.Single(all);
        Assert.Equal(saved.Id, all[0].Id);
    }

    // ----------------- Потокобезпечність -----------------

    [Fact]
    public async Task CreateAsync_ParallelInserts_AllAreStored()
    {
        var svc = NewService();
        const int total = 5_000;

        var tasks = Enumerable.Range(0, total)
            .Select(_ => svc.CreateAsync(Student.CreateNew()))
            .ToArray();
        await Task.WhenAll(tasks);

        var all = await svc.ReadAllAsync();
        Assert.Equal(total, all.Count());
    }

    [Fact]
    public async Task MixedParallelOperations_DoNotCorruptState()
    {
        var svc = NewService();
        var seeded = Enumerable.Range(0, 1_000).Select(_ => Student.CreateNew()).ToList();
        foreach (var s in seeded) await svc.CreateAsync(s);

        var updateTasks = Enumerable.Range(0, 500).Select(i =>
        {
            seeded[i].Age = 42;
            return svc.UpdateAsync(seeded[i]);
        });

        var createTasks = Enumerable.Range(0, 500).Select(_ =>
            svc.CreateAsync(Student.CreateNew()));

        var removeTasks = Enumerable.Range(500, 500).Select(i =>
            svc.RemoveAsync(seeded[i]));

        await Task.WhenAll(updateTasks.Concat(createTasks).Concat(removeTasks));

        var all = (await svc.ReadAllAsync()).ToList();
        // 1000 seed - 500 removed + 500 created = 1000
        Assert.Equal(1_000, all.Count);

        // оновлені 500 елементів (із перших seeded[0..500]) мають вік 42
        var updatedIds = seeded.Take(500).Select(s => s.Id).ToHashSet();
        foreach (var s in all.Where(s => updatedIds.Contains(s.Id)))
            Assert.Equal(42, s.Age);

        // видалені 500 елементів (seeded[500..1000]) відсутні
        var removedIds = seeded.Skip(500).Select(s => s.Id).ToHashSet();
        Assert.DoesNotContain(all, s => removedIds.Contains(s.Id));
    }

    [Fact]
    public async Task SaveAsync_ConcurrentSaves_AllSucceed()
    {
        var svc = NewService();
        for (int i = 0; i < 100; i++) await svc.CreateAsync(Student.CreateNew());

        var tasks = Enumerable.Range(0, 10).Select(_ => svc.SaveAsync()).ToArray();
        var results = await Task.WhenAll(tasks);

        Assert.All(results, Assert.True);
        Assert.True(File.Exists(_filePath));
        // Файл має бути валідним JSON-масивом
        var content = await File.ReadAllTextAsync(_filePath);
        Assert.StartsWith("[", content.TrimStart());
        Assert.EndsWith("]", content.TrimEnd());
    }
}
