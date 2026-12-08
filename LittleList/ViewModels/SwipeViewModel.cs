using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LittleList.Models;
using LittleList.Services;

namespace LittleList.ViewModels;

public partial class SwipeViewModel(NameDatabase db) : ObservableObject
{
    readonly Queue<BabyName> _queue = new();

    public const string Boys = "Boys";
    public const string Girls = "Girls";
    public const string Both = "Both";

    /// Segments of the "Show names for" control, in display order.
    public string[] FilterOptions { get; } = [Boys, Girls, Both];

    [ObservableProperty] string selectedFilter = Both;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCurrent), nameof(IsDeckEmpty),
        nameof(OriginTag), nameof(HasOrigin), nameof(RankTag), nameof(HasRank),
        nameof(HasTags), nameof(HasPronunciation), nameof(HasMeaning),
        nameof(PassLabel), nameof(LoveLabel))]
    BabyName? current;

    public bool HasCurrent => Current is not null;
    public bool IsDeckEmpty => Current is null;

    public string? OriginTag => string.IsNullOrWhiteSpace(Current?.Origin) ? null : $"{Current.Origin} origin";
    public bool HasOrigin => OriginTag is not null;

    public string? RankTag => Current is { Rank: > 0 } n ? $"{Ordinal(n.Rank)} most popular" : null;
    public bool HasRank => RankTag is not null;

    public bool HasTags => HasOrigin || HasRank;
    public bool HasPronunciation => !string.IsNullOrWhiteSpace(Current?.Pronunciation);
    public bool HasMeaning => !string.IsNullOrWhiteSpace(Current?.Meaning);

    public string PassLabel => Current is null ? "Pass" : $"Pass on {Current.Text}";
    public string LoveLabel => Current is null ? "Love" : $"Love {Current.Text}";

    Gender? Filter => SelectedFilter switch { Boys => Gender.Boy, Girls => Gender.Girl, _ => null };

    partial void OnSelectedFilterChanged(string value) => LoadCommand.Execute(null);

    [RelayCommand]
    void SelectFilter(string filter) => SelectedFilter = filter;

    int _loadVersion;

    [RelayCommand(AllowConcurrentExecutions = true)]
    public async Task LoadAsync()
    {
        // Quick filter taps can overlap; only the newest load may update the deck.
        var version = ++_loadVersion;
        var deck = await db.GetDeckAsync(Filter, 50);
        if (version != _loadVersion) return;

        _queue.Clear();
        foreach (var n in deck) _queue.Enqueue(n);
        Current = _queue.Count > 0 ? _queue.Dequeue() : null;
    }

    async Task FillAsync()
    {
        foreach (var n in await db.GetDeckAsync(Filter, 50))
            _queue.Enqueue(n);
    }

    public async Task DecideAsync(DecisionStatus status)
    {
        if (Current is null) return;
        await db.SaveDecisionAsync(Current.Id, status);
        if (_queue.Count == 0) await FillAsync();
        Current = _queue.Count > 0 ? _queue.Dequeue() : null;
    }

    static string Ordinal(int n)
    {
        var suffix = (n % 100) is 11 or 12 or 13 ? "th" : (n % 10) switch
        {
            1 => "st",
            2 => "nd",
            3 => "rd",
            _ => "th"
        };
        return $"{n}{suffix}";
    }
}
