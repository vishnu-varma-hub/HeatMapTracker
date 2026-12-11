using HeatMapTracker.Views;

namespace HeatMapTracker;

/// <summary>
/// Root application object.
/// The main page is resolved in <see cref="CreateWindow"/> (not injected in the constructor) so that
/// App.xaml's resources are loaded before the page's XAML looks up StaticResources such as colours.
/// </summary>
public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
    }

    /// <summary>Creates the single app window hosting a NavigationPage.</summary>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var mainPage = _services.GetRequiredService<MainPage>();
        return new Window(new NavigationPage(mainPage));
    }
}
