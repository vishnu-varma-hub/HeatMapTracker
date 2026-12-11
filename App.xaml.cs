using HeatMapTracker.Views;

namespace HeatMapTracker;

/// <summary>
/// Root application object. The main page is supplied by dependency injection.
/// </summary>
public partial class App : Application
{
    private readonly MainPage _mainPage;

    public App(MainPage mainPage)
    {
        InitializeComponent();
        _mainPage = mainPage;
    }

    /// <summary>Creates the single app window hosting a NavigationPage.</summary>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(_mainPage));
    }
}
