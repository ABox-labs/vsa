using System.Collections.Concurrent;
using System.Globalization;
using System.Runtime.CompilerServices;
using ABox.Messages.Envelopes.Results;
using ABox.Serialization;
using ABox.Serialization.Converters;
using ABox.Vsa.Domain;

namespace ABox.Vsa.Infrastructure;

internal sealed class JsonFolder<T, TId>(ISerializer serializer, string folder)
    where T : Entity<TId>
    where TId : notnull
{
    private const string Extension = ".json";
    private const string TemporaryExtension = ".tmp";

    private static readonly ConditionalWeakTable<ISerializer, ConcurrentDictionary<string, JsonFolder<T, TId>>> folders = new();

    private readonly SemaphoreSlim gate = new(1, 1);
    private readonly Dictionary<string, T> cache = new();

    public static JsonFolder<T, TId> Of(ISerializer serializer, string folder)
    {
        return folders.GetValue(serializer, _ => new ConcurrentDictionary<string, JsonFolder<T, TId>>())
            .GetOrAdd(Path.GetFullPath(folder), path => new JsonFolder<T, TId>(serializer, path));
    }

    public async Task<T?> GetAsync(TId id, CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            string file = FileOf(id);
            return cache.ContainsKey(file) || File.Exists(file) ? await LoadAsync(file).ConfigureAwait(false) : null;
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task<IReadOnlyList<T>> ListAsync(CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            List<T> entities = new();
            foreach(string file in Directory.Exists(folder) ? Directory.GetFiles(folder, "*" + Extension) : [])
            {
                cancellationToken.ThrowIfCancellationRequested();
                entities.Add(await LoadAsync(file).ConfigureAwait(false));
            }
            return entities;
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task SaveAsync(IReadOnlyDictionary<TId, T?> changes, CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            Directory.CreateDirectory(folder);
            foreach(KeyValuePair<TId, T?> change in changes)
            {
                cancellationToken.ThrowIfCancellationRequested();
                string file = FileOf(change.Key);
                if(change.Value is null)
                {
                    File.Delete(file);
                    cache.Remove(file);
                }
                else
                {
                    await WriteAsync(file, serializer.ToJson(change.Value)).ConfigureAwait(false);
                    cache[file] = change.Value;
                }
            }
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<T> LoadAsync(string file)
    {
        if(cache.TryGetValue(file, out T? cached))
        {
            return cached;
        }
        using StreamReader reader = new(file);
        Result<T> read = serializer.FromJson<T>(await reader.ReadToEndAsync().ConfigureAwait(false));
        if(read.Error is { } error)
        {
            throw new InvalidDataException($"The file {file} has no valid {typeof(T).Name}: {error.Message}");
        }
        if(read.Value.Id is null || FileOf(read.Value.Id) != file)
        {
            throw new InvalidDataException($"The name of the file {file} is not the ID of its {typeof(T).Name}.");
        }
        cache[file] = read.Value;
        return read.Value;
    }

    private static async Task WriteAsync(string file, string text)
    {
        string temporary = file + TemporaryExtension;
        using(StreamWriter writer = new(temporary))
        {
            await writer.WriteAsync(text).ConfigureAwait(false);
        }
        if(File.Exists(file))
        {
            File.Replace(temporary, file, null);
        }
        else
        {
            File.Move(temporary, file);
        }
    }

    private string FileOf(TId id)
    {
        return Path.Combine(folder, Uri.EscapeDataString(Convert.ToString(id, CultureInfo.InvariantCulture)!) + Extension);
    }
}
