using SQLite;

namespace LittleList.Models;

public enum Gender { Boy = 0, Girl = 1 }
public enum DecisionStatus { Saved = 0, Discarded = 1 }

public class BabyName
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Indexed] public string Text { get; set; } = "";
    public Gender Gender { get; set; }
    public int Rank { get; set; }          // popularity, 1 = most popular
    public string? Origin { get; set; }
    public string? Meaning { get; set; }
    public string? Pronunciation { get; set; }
}

public class Decision
{
    [PrimaryKey] public int NameId { get; set; }
    public DecisionStatus Status { get; set; }
    public DateTime DecidedAt { get; set; }
}

public class NameList
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Title { get; set; } = "";
}

public class ListEntry
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Indexed] public int ListId { get; set; }
    [Indexed] public int NameId { get; set; }
}