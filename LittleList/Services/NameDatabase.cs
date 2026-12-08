using LittleList.Models;
using SQLite;
using System.Text.Json;

namespace LittleList.Services;

public class NameDatabase
{
    readonly SQLiteAsyncConnection _db =
        new(Path.Combine(FileSystem.AppDataDirectory, "littlelist.db3"));
    readonly SemaphoreSlim _initLock = new(1, 1);
    bool _ready;

    public async Task InitAsync()
    {
        if (_ready) return;
        await _initLock.WaitAsync();
        try
        {
            if (_ready) return;
            await _db.CreateTableAsync<BabyName>();
            await _db.CreateTableAsync<Decision>();
            await _db.CreateTableAsync<NameList>();
            await _db.CreateTableAsync<ListEntry>();

            if (await _db.Table<BabyName>().CountAsync() == 0)
            {
                await using var stream = await FileSystem.OpenAppPackageFileAsync("names.json");
                var names = await JsonSerializer.DeserializeAsync<List<BabyName>>(
                    stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (names is not null) await _db.InsertAllAsync(names);
            }
            _ready = true;
        }
        finally { _initLock.Release(); }
    }

    /// Undecided names, most popular first. gender == null means both.
    public async Task<List<BabyName>> GetDeckAsync(Gender? gender, int take)
    {
        await InitAsync();
        var sql = """
            SELECT n.* FROM BabyName n
            LEFT JOIN Decision d ON d.NameId = n.Id
            WHERE d.NameId IS NULL
            """;
        if (gender is null)
            return await _db.QueryAsync<BabyName>(sql + " ORDER BY n.Rank LIMIT ?", take);

        return await _db.QueryAsync<BabyName>(
            sql + " AND n.Gender = ? ORDER BY n.Rank LIMIT ?", (int)gender, take);
    }

    public async Task SaveDecisionAsync(int nameId, DecisionStatus status)
    {
        await InitAsync();
        await _db.InsertOrReplaceAsync(new Decision
        {
            NameId = nameId,
            Status = status,
            DecidedAt = DateTime.UtcNow
        });
    }
}