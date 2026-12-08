using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LittleList.Models;
using LittleList.Services;

namespace LittleList.ViewModels;

public partial class SwipeViewModel(NameDatabase db) : ObservableObject
{
    readonly Queue<BabyName> _queue = new();

    public string[] FilterOptions { get; } = ["Both", "Boys", "Girls"];

    [ObservableProperty] int filterIndex;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCurrent), nameof(IsDeckEmpty))]
    BabyName? current;

    public bool HasCurrent => Current is not null;
    public bool IsDeckEmpty => Current is null;

    Gender? Filter => FilterIndex switch { 1 => Gender.Boy, 2 => Gender.Girl, _ => null };

    partial void OnFilterIndexChanged(int value) => LoadCommand.Execute(null);

    [RelayCommand]
    public async Task LoadAsync()
    {
        _queue.Clear();
        await FillAsync();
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
}