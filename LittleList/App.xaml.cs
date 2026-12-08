using Microsoft.Extensions.DependencyInjection;

namespace LittleList;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // LittleList is designed for light mode only; ignore the device's dark mode setting.
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}