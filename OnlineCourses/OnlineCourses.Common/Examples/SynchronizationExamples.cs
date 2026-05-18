namespace OnlineCourses.Common.Examples;

// Демонстрації базових примітивів синхронізації .NET:
// lock, Monitor, Mutex, Semaphore(Slim), AutoResetEvent, ManualResetEventSlim, Interlocked, ReaderWriterLockSlim
public static class SynchronizationExamples
{
    // ---------------- 1. lock (System.Threading.Lock у .NET 9 або object у .NET 8) ----------------
    // lock — найпростіший спосіб взаємного виключення на одному об'єкті у межах процесу.
    private static readonly object _lockObj = new();
    private static int _lockCounter;

    public static int RunLockExample(int iterations = 10_000)
    {
        _lockCounter = 0;
        Parallel.For(0, iterations, _ =>
        {
            lock (_lockObj)
            {
                _lockCounter++;
            }
        });
        return _lockCounter;
    }

    // ---------------- 2. Monitor (низькорівневий аналог lock) ----------------
    private static readonly object _monitorObj = new();
    private static int _monitorCounter;

    public static int RunMonitorExample(int iterations = 10_000)
    {
        _monitorCounter = 0;
        Parallel.For(0, iterations, _ =>
        {
            bool acquired = false;
            try
            {
                Monitor.Enter(_monitorObj, ref acquired);
                _monitorCounter++;
            }
            finally
            {
                if (acquired) Monitor.Exit(_monitorObj);
            }
        });
        return _monitorCounter;
    }

    // ---------------- 3. Interlocked — атомарні операції без блокувань ----------------
    private static int _interlockedCounter;

    public static int RunInterlockedExample(int iterations = 10_000)
    {
        _interlockedCounter = 0;
        Parallel.For(0, iterations, _ => Interlocked.Increment(ref _interlockedCounter));
        return _interlockedCounter;
    }

    // ---------------- 4. SemaphoreSlim — обмеження одночасних потоків (асинхронно) ----------------
    public static async Task<int> RunSemaphoreExampleAsync(int parallelTasks = 10, int maxConcurrent = 3)
    {
        var semaphore = new SemaphoreSlim(maxConcurrent, maxConcurrent);
        int maxObserved = 0;
        int current = 0;

        var tasks = Enumerable.Range(0, parallelTasks).Select(async _ =>
        {
            await semaphore.WaitAsync();
            try
            {
                int now = Interlocked.Increment(ref current);
                InterlockedMax(ref maxObserved, now);
                await Task.Delay(20);
                Interlocked.Decrement(ref current);
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks);
        return maxObserved;
    }

    // ---------------- 5. AutoResetEvent — сигналізує одному потоку, що очікує ----------------
    public static int RunAutoResetEventExample()
    {
        var are = new AutoResetEvent(false);
        int produced = 0, consumed = 0;

        var producer = Task.Run(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(10);
                Interlocked.Increment(ref produced);
                are.Set(); // розбудити одного очікувача
            }
        });

        var consumer = Task.Run(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                are.WaitOne(); // зачекати на сигнал
                Interlocked.Increment(ref consumed);
            }
        });

        Task.WaitAll(producer, consumer);
        return consumed;
    }

    // ---------------- 6. ManualResetEventSlim — сигналізує всім очікувачам ----------------
    public static int RunManualResetEventExample(int waiters = 5)
    {
        using var mre = new ManualResetEventSlim(false);
        int passed = 0;

        var tasks = Enumerable.Range(0, waiters).Select(_ => Task.Run(() =>
        {
            mre.Wait();
            Interlocked.Increment(ref passed);
        })).ToArray();

        Thread.Sleep(20);
        mre.Set(); // відкрити «ворота» одночасно для всіх

        Task.WaitAll(tasks);
        return passed;
    }

    // ---------------- 7. Mutex — міжпроцесний/іменований замок ----------------
    public static int RunMutexExample(int iterations = 1_000)
    {
        using var mutex = new Mutex();
        int counter = 0;
        Parallel.For(0, iterations, _ =>
        {
            mutex.WaitOne();
            try { counter++; }
            finally { mutex.ReleaseMutex(); }
        });
        return counter;
    }

    // ---------------- 8. ReaderWriterLockSlim — багато читачів / один писач ----------------
    public static (int reads, int writes) RunReaderWriterLockExample()
    {
        var rwLock = new ReaderWriterLockSlim();
        var data = new List<int>();
        int reads = 0, writes = 0;

        var writers = Enumerable.Range(0, 10).Select(i => Task.Run(() =>
        {
            rwLock.EnterWriteLock();
            try { data.Add(i); Interlocked.Increment(ref writes); }
            finally { rwLock.ExitWriteLock(); }
        }));

        var readers = Enumerable.Range(0, 20).Select(_ => Task.Run(() =>
        {
            rwLock.EnterReadLock();
            try { _ = data.Count; Interlocked.Increment(ref reads); }
            finally { rwLock.ExitReadLock(); }
        }));

        Task.WaitAll(writers.Concat(readers).ToArray());
        rwLock.Dispose();
        return (reads, writes);
    }

    // допоміжний атомарний max
    private static void InterlockedMax(ref int target, int value)
    {
        int snapshot;
        do
        {
            snapshot = target;
            if (value <= snapshot) return;
        } while (Interlocked.CompareExchange(ref target, value, snapshot) != snapshot);
    }
}
