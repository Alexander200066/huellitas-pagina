namespace huellitas;

public partial class MainPage : ContentPage
{
    private View? _activeView;

    public MainPage()
    {
        InitializeComponent();
        PageRoot.SizeChanged += OnPageSizeChanged;
    }

    private void OnStartClicked(object? sender, EventArgs e)
    {
        WelcomeView.IsVisible = false;
        LoginView.IsVisible = true;
        _ = AnimateIn(LoginView);
    }

    private void OnLoginClicked(object? sender, EventArgs e)
    {
        LoginView.IsVisible = false;
        AppView.IsVisible = true;
        ShowView(HomeView);
    }

    private void OnPasswordClicked(object? sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
    }

    private void OnHomeClicked(object? sender, EventArgs e) => ShowView(HomeView);

    private void OnReportClicked(object? sender, EventArgs e) => ShowView(ReportView);

    private void OnAlertsClicked(object? sender, EventArgs e) => ShowView(AlertsView);

    private void OnProfileClicked(object? sender, EventArgs e) => ShowView(ProfileView);

    private void OnLogoutClicked(object? sender, EventArgs e)
    {
        AppView.IsVisible = false;
        LoginView.IsVisible = true;
        _ = AnimateIn(LoginView);
    }

    private void OnLostSelected(object? sender, TappedEventArgs e)
    {
        LostCheck.IsVisible = true;
        FoundCheck.IsVisible = false;
    }

    private void ShowView(View view)
    {
        HomeView.IsVisible = false;
        ReportView.IsVisible = false;
        AlertsView.IsVisible = false;
        ProfileView.IsVisible = false;
        view.IsVisible = true;
        _activeView = view;
        _ = AnimateIn(view);
    }

    private static async Task AnimateIn(VisualElement view)
    {
        view.Opacity = 0;
        view.TranslationY = 12;
        await Task.WhenAll(
            view.FadeToAsync(1, 220, Easing.CubicOut),
            view.TranslateToAsync(0, 0, 220, Easing.CubicOut));
    }

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        var compact = PageRoot.Width > 0 && PageRoot.Width < 700;
        Sidebar.IsVisible = !compact;
        BottomBar.IsVisible = compact;
        Grid.SetColumn(MainContent, compact ? 0 : 1);
        AppView.ColumnDefinitions.Clear();
        AppView.ColumnDefinitions.Add(new ColumnDefinition { Width = compact ? new GridLength(0) : new GridLength(190) });
        AppView.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
    }
}