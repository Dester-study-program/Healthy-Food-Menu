using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KursFinal.Window;

public partial class Buckwheatfitness : ContentPage
{
    private readonly List<MealPlanDay> mealPlanDays;

    public Buckwheatfitness()
    {
        InitializeComponent();

        mealPlanDays = GenerateMealPlan();
        LoadMealPlan();
        AnimatePlanets();

        AppTheme.ThemeChanged += ApplyTheme;
        ApplyTheme();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        AppTheme.ThemeChanged -= ApplyTheme;
    }

    private void ApplyTheme()
    {
        this.BackgroundColor = AppTheme.IsDark ? Color.FromArgb("#1E1E1E") : Colors.White;

        HeaderFrame.BackgroundColor = AppTheme.IsDark ? Color.FromArgb("#3F51B5") : Color.FromArgb("#5C6BC0");
        HeaderTitle.TextColor = AppTheme.IsDark ? Colors.White : Colors.White;
        HeaderSubtitle.TextColor = AppTheme.IsDark ? Colors.White : Color.FromArgb("#DDFFE0");

        foreach (var child in MealPlanStack.Children)
        {
            if (child is Frame f && f.Content is VerticalStackLayout layout)
            {
                f.BackgroundColor = AppTheme.IsDark ? Color.FromArgb("#2E2E2E") : Colors.White;
                foreach (var lbl in layout.Children)
                    if (lbl is Label l) l.TextColor = AppTheme.IsDark ? Colors.White : Colors.Black;
            }
        }
    }

    private List<MealPlanDay> GenerateMealPlan()
    {
        var list = new List<MealPlanDay>();

        string[] breakfasts = {
        "Гречка с молоком 150г", "Омлет с гречкой 180г", "Творожная запеканка 150г", "Йогурт с гречкой 150г", "Овсянка с гречкой 120г",
        "Гречка + банан 150г", "Омлет с овощами 180г", "Творог с медом 150г", "Йогурт 150г", "Гречка + фрукты 150г",
        "Омлет с гречкой 180г", "Творожная запеканка 150г", "Гречка с молоком 150г", "Йогурт 150г", "Омлет с овощами 180г",
        "Гречка + банан 150г", "Творог с медом 150г", "Йогурт с ягодами 150г", "Овсянка с гречкой 120г", "Гречка с молоком 150г",
        "Омлет с гречкой 180г", "Творожная запеканка 150г", "Йогурт с гречкой 150г", "Гречка + фрукты 150г", "Омлет с овощами 180г",
        "Гречка + банан 150г", "Творог с медом 150г", "Йогурт 150г", "Овсянка с гречкой 120г", "Гречка с молоком 150г"
    };

        string[] lunches = {
        "Гречка + курица 200г", "Рыба + гречка 200г", "Куриное филе + салат 180г", "Лосось + гречка 180г", "Индейка + овощи 200г",
        "Гречка + рыба 200г", "Курица + овощи 200г", "Лосось + брокколи 180г", "Гречка + курица 200г", "Куриное филе + салат 180г",
        "Рыба + гречка 200г", "Лосось + овощи 180г", "Гречка + курица 200г", "Курица + брокколи 200г", "Индейка + салат 180г",
        "Гречка + рыба 200г", "Курица + овощи 200г", "Лосось + брокколи 180г", "Гречка + курица 200г", "Куриное филе + салат 180г",
        "Рыба + гречка 200г", "Лосось + овощи 180г", "Гречка + курица 200г", "Курица + брокколи 200г", "Индейка + салат 180г",
        "Гречка + рыба 200г", "Курица + овощи 200г", "Лосось + брокколи 180г", "Гречка + курица 200г", "Куриное филе + салат 180г"
    };

        string[] snacks1 = {
        "Орехи 30г", "Банан 100г", "Яблоки 150г", "Миндаль 30г", "Протеиновый батончик 50г",
        "Фрукты 150г", "Йогурт 120г", "Орехи 30г", "Банан 100г", "Протеиновый шейк 200мл",
        "Орехи 30г", "Банан 100г", "Яблоки 150г", "Миндаль 30г", "Протеиновый батончик 50г",
        "Фрукты 150г", "Йогурт 120г", "Орехи 30г", "Банан 100г", "Протеиновый шейк 200мл",
        "Орехи 30г", "Банан 100г", "Яблоки 150г", "Миндаль 30г", "Протеиновый батончик 50г",
        "Фрукты 150г", "Йогурт 120г", "Орехи 30г", "Банан 100г", "Протеиновый шейк 200мл"
    };

        string[] snacks2 = {
        "Фрукты 150г", "Йогурт 120г", "Протеиновый шейк 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Протеиновый шейк 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Протеиновый шейк 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Протеиновый шейк 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Протеиновый шейк 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Протеиновый шейк 200мл", "Орехи 30г", "Банан 100г"
    };

        string[] dinners = {
        "Гречка + курица 200г", "Лосось + овощи 180г", "Индейка + салат 180г", "Рыба + гречка 200г", "Стейк + овощи 200г",
        "Гречка + рыба 200г", "Курица + салат 180г", "Лосось + брокколи 180г", "Гречка + курица 200г", "Куриное филе + овощи 180г",
        "Индейка + салат 180г", "Рыба + гречка 200г", "Стейк + овощи 200г", "Гречка + курица 200г", "Лосось + салат 180г",
        "Гречка + рыба 200г", "Курица + овощи 180г", "Индейка + салат 180г", "Рыба + гречка 200г", "Стейк + овощи 200г",
        "Гречка + курица 200г", "Лосось + овощи 180г", "Курица + салат 180г", "Рыба + гречка 200г", "Стейк + овощи 200г",
        "Гречка + рыба 200г", "Курица + овощи 180г", "Индейка + салат 180г", "Лосось + брокколи 180г", "Гречка + курица 200г"
    };

        for (int i = 0; i < 30; i++)
        {
            list.Add(new MealPlanDay(
                i + 1,
                breakfasts[i],
                snacks1[i],
                lunches[i],
                snacks2[i],
                dinners[i]
            ));
        }

        return list;
    }


    private void LoadMealPlan()
    {
        MealPlanStack.Children.Clear();
        int delayIndex = 0;
        foreach (var day in mealPlanDays)
        {
            var frame = new Frame
            {
                CornerRadius = 14,
                HasShadow = true,
                Padding = 12,
                BackgroundColor = day.FrameBackground,
                Opacity = 0,
                TranslationY = 25,
                Content = new VerticalStackLayout
                {
                    Spacing = 6,
                    Children =
                    {
                        new Label { Text = $"День {day.Number}", FontAttributes = FontAttributes.Bold, FontSize = 18, TextColor = day.TextColor },
                        new BoxView { HeightRequest = 1, BackgroundColor = Colors.LightGray },
                        new Label { Text = $"🍳 {day.Breakfast}", TextColor = day.TextColor },
                        new Label { Text = $"🍎 {day.Snack1}", TextColor = day.TextColor },
                        new Label { Text = $"🍛 {day.Lunch}", TextColor = day.TextColor },
                        new Label { Text = $"🥜 {day.Snack2}", TextColor = day.TextColor },
                        new Label { Text = $"🥗 {day.Dinner}", TextColor = day.TextColor }
                    }
                }
            };
            MealPlanStack.Children.Add(frame);
            AnimateFrame(frame, delayIndex++);
        }
    }

    private async void AnimateFrame(Frame frame, int index)
    {
        await Task.Delay(index * 120);
        await frame.FadeTo(1, 600);
        await frame.TranslateTo(0, 0, 600);
    }

    private async void AnimatePlanets()
    {
        Color[] colors = { Colors.Red, Colors.Orange, Colors.Yellow, Colors.Green, Colors.Blue, Colors.Indigo, Colors.Violet };
        int i = 0;
        while (true)
        {
            PlanetLeft.BackgroundColor = colors[i];
            PlanetRight.BackgroundColor = colors[i];
            i = (i + 1) % colors.Length;
            await Task.Delay(500);
        }
    }

    private void ThemeButton_OnClicked(object sender, EventArgs e)
    {
        AppTheme.ToggleTheme();
    }
}
