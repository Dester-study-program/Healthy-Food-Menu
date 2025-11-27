using Microsoft.Maui.Controls;

namespace KursFinal;

public partial class App : Application
{

    public App()
    {
        InitializeComponent();

        // Главная страница с NavigationPage
        // Навигационный бар будет скрыт на MainPage
        MainPage = new NavigationPage(new MainPage())
        {
            BarBackgroundColor = Colors.Transparent,
            BarTextColor = Colors.Transparent
        };
    }
}
