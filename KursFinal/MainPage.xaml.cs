using Microsoft.Maui.Controls;
using KursFinal.Window;

namespace KursFinal;

public partial class MainPage : ContentPage
{
    private bool isDarkTheme = false;

    // Флаг, чтобы анимация запускалась только один раз
    private bool hasAnimatedCards = false;

    public MainPage()
    {
        InitializeComponent();

        NavigationPage.SetHasNavigationBar(this, false);

        // Добавляем анимацию нажатия
        AddTapEffect(Card1, OnButtonClicked1);
        AddTapEffect(Card2, OnButtonClicked2);
        AddTapEffect(Card3, OnButtonClicked3);
        AddTapEffect(ProfileCard, OnEditProfileClicked);
        AddTapEffect(StatsCard, OnViewStatsClicked);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Запуск анимации только один раз
        if (!hasAnimatedCards)
        {
            FadeInCardsSequentially();
            hasAnimatedCards = true;
        }
    }

    private void AddTapEffect(Frame frame, EventHandler clickHandler)
    {
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (s, e) =>
        {
            clickHandler?.Invoke(frame, EventArgs.Empty);
            await frame.ScaleTo(0.95, 100, Easing.CubicInOut);
            await frame.ScaleTo(1, 100, Easing.CubicInOut);
        };
        frame.GestureRecognizers.Add(tap);
    }

    private async void FadeInCardsSequentially()
    {
        var frames = new[] { Card1, Card2, Card3, ProfileCard, StatsCard };

        foreach (var frame in frames)
        {
            frame.Opacity = 0;
            await frame.FadeTo(1, 400, Easing.CubicInOut);
            await Task.Delay(150); // задержка между карточками
        }
    }

    // ---------------------- ТЕМА ----------------------
    private async void ThemeButton_OnClicked(object sender, EventArgs e)
    {
        isDarkTheme = !isDarkTheme;
        ApplyTheme();

        await ThemeButton.ScaleTo(1.2, 100);
        await ThemeButton.ScaleTo(1.0, 100);
    }

    private void ApplyTheme()
    {
        if (isDarkTheme)
        {
            Resources["PageBackgroundColor"] = Resources["PageBackgroundColorDark"];
            Resources["CardBackgroundColor"] = Resources["CardBackgroundColorDark"];
            Resources["CardTextColor"] = Resources["CardTextColorDark"];
        }
        else
        {
            Resources["PageBackgroundColor"] = Color.FromArgb("#F4F4F8");
            Resources["CardBackgroundColor"] = Color.FromArgb("#FFFFFF");
            Resources["CardTextColor"] = Color.FromArgb("#333333");
        }
    }

    // ---------------------- НАВИГАЦИЯ ----------------------
    private async void OnButtonClicked1(object sender, EventArgs e) => await Navigation.PushAsync(new Champion());
    private async void OnButtonClicked2(object sender, EventArgs e) => await Navigation.PushAsync(new Buckwheatfitness());
    private async void OnButtonClicked3(object sender, EventArgs e) => await Navigation.PushAsync(new Curddawn());

    private async void OnEditProfileClicked(object sender, EventArgs e) => await Navigation.PushAsync(new EditProfilePage());
    private async void OnViewStatsClicked(object sender, EventArgs e) => await Navigation.PushAsync(new StatsPage());
}
