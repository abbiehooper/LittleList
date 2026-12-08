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
                SaveLabel.Opacity = Math.Clamp(e.TotalX / SwipeThreshold, 0, 1);
                NopeLabel.Opacity = Math.Clamp(-e.TotalX / SwipeThreshold, 0, 1);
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

        await Task.WhenAll(
            Card.TranslateToAsync(direction * Width * 1.5, Card.TranslationY, 250, Easing.CubicIn),
            Card.RotateToAsync(direction * 30, 250));

        await _vm.DecideAsync(direction > 0 ? DecisionStatus.Saved : DecisionStatus.Discarded);
        ResetCard();
        _busy = false;
    }

    async Task SnapBackAsync()
    {
        _busy = true;
        await Task.WhenAll(
            Card.TranslateToAsync(0, 0, 200, Easing.SpringOut),
            Card.RotateToAsync(0, 200),
            SaveLabel.FadeToAsync(0, 150),
            NopeLabel.FadeToAsync(0, 150));
        _busy = false;
    }

    void ResetCard()
    {
        Card.TranslationX = Card.TranslationY = Card.Rotation = 0;
        SaveLabel.Opacity = NopeLabel.Opacity = 0;
    }

    void OnSaveClicked(object? s, EventArgs e) => _ = FlyOffAsync(1);
    void OnDiscardClicked(object? s, EventArgs e) => _ = FlyOffAsync(-1);
}