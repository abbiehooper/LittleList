using LittleList.Models;
using LittleList.ViewModels;

namespace LittleList.Views;

public partial class SwipePage : ContentPage
{
    const double SwipeThreshold = 120;
    readonly SwipeViewModel _vm;
    bool _busy;

    public SwipePage(SwipeViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        _vm.PropertyChanged += OnViewModelPropertyChanged;
    }

    // When the deck changes for any reason other than a swipe (e.g. a new filter),
    // fade the new card in instead of swapping it abruptly.
    async void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(SwipeViewModel.Current) || _busy || !_vm.HasCurrent) return;

        Card.AbortAnimation("FadeTo");
        Card.Opacity = 0;
        await Card.FadeToAsync(1, 160, Easing.CubicOut);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCommand.ExecuteAsync(null);
    }

    void OnPan(object? sender, PanUpdatedEventArgs e)
    {
        if (_busy) return;

        switch (e.StatusType)
        {
            case GestureStatus.Running:
                Card.TranslationX = e.TotalX;
                Card.TranslationY = e.TotalY * 0.3;
                Card.Rotation = e.TotalX / 20;
                LoveStamp.Opacity = Math.Clamp(e.TotalX / SwipeThreshold, 0, 1);
                PassStamp.Opacity = Math.Clamp(-e.TotalX / SwipeThreshold, 0, 1);
                break;

            case GestureStatus.Completed:
            case GestureStatus.Canceled:
                if (Math.Abs(Card.TranslationX) > SwipeThreshold)
                    _ = FlyOffAsync(Math.Sign(Card.TranslationX));
                else
                    _ = SnapBackAsync();
                break;
        }
    }

    async Task FlyOffAsync(int direction)
    {
        if (_busy) return;
        _busy = true;

        // Show the matching stamp when the card is sent off with a button.
        var stamp = direction > 0 ? LoveStamp : PassStamp;
        await Task.WhenAll(
            stamp.FadeToAsync(1, 100),
            Card.TranslateToAsync(direction * Width * 1.5, Card.TranslationY, 250, Easing.CubicIn),
            Card.RotateToAsync(direction * 30, 250));

        await _vm.DecideAsync(direction > 0 ? DecisionStatus.Saved : DecisionStatus.Discarded);
        ResetCard();

        // Let the next name settle in gently.
        Card.Opacity = 0;
        Card.Scale = 0.96;
        await Task.WhenAll(
            Card.FadeToAsync(1, 180, Easing.CubicOut),
            Card.ScaleToAsync(1, 180, Easing.CubicOut));
        _busy = false;
    }

    async Task SnapBackAsync()
    {
        _busy = true;
        await Task.WhenAll(
            Card.TranslateToAsync(0, 0, 200, Easing.SpringOut),
            Card.RotateToAsync(0, 200),
            LoveStamp.FadeToAsync(0, 150),
            PassStamp.FadeToAsync(0, 150));
        _busy = false;
    }

    void ResetCard()
    {
        Card.TranslationX = Card.TranslationY = Card.Rotation = 0;
        LoveStamp.Opacity = PassStamp.Opacity = 0;
    }

    void OnLoveClicked(object? s, EventArgs e) => _ = FlyOffAsync(1);
    void OnPassClicked(object? s, EventArgs e) => _ = FlyOffAsync(-1);
}