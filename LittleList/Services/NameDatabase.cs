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

            await SyncNamesAsync();
            _ready = true;
        }
        finally { _initLock.Release(); }
    }

    /// Brings the names table in line with names.json: adds new names and refreshes the
    /// details of existing ones, so edits to the file show up without clearing app data.
    /// Saved decisions are kept.
    async Task SyncNamesAsync()
    {
        await using var stream = await FileSystem.OpenAppPackageFileAsync("names.json");
        var names = await JsonSerializer.DeserializeAsync<List<BabyName>>(
            stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (names is null) return;

        var existing = (await _db.Table<BabyName>().ToListAsync())
            .GroupBy(n => (n.Text, n.Gender))
            .ToDictionary(g => g.Key, g => g.First());

        var toInsert = new List<BabyName>();
        var toUpdate = new List<BabyName>();
        foreach (var name in names)
        {
            if (!existing.TryGetValue((name.Text, name.Gender), out var row))
            {
                toInsert.Add(name);
                continue;
            }
            if (row.Rank == name.Rank && row.Origin == name.Origin &&
                row.Meaning == name.Meaning && row.Pronunciation == name.Pronunciation)
                continue;

            row.Rank = name.Rank;
            row.Origin = name.Origin;
            row.Meaning = name.Meaning;
            row.Pronunciation = name.Pronunciation;
            toUpdate.Add(row);
        }

        if (toInsert.Count > 0) await _db.InsertAllAsync(toInsert);
        if (toUpdate.Count > 0) await _db.UpdateAllAsync(toUpdate);
    }

    /// Undecided names, most popular first; names without a rank (0) come last. gender == null means both.
    public async Task<List<BabyName>> GetDeckAsync(Gender? gender, int take)
    {
        await InitAsync();
        var sql = """
            SELECT n.* FROM BabyName n
            LEFT JOIN Decision d ON d.NameId = n.Id
            WHERE d.NameId IS NULL
            """;
        if (gender is null)
            return await _db.QueryAsync<BabyName>(sql + " ORDER BY n.Rank = 0, n.Rank LIMIT ?", take);

        return await _db.QueryAsync<BabyName>(
            sql + " AND n.Gender = ? ORDER BY n.Rank = 0, n.Rank LIMIT ?", (int)gender, take);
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