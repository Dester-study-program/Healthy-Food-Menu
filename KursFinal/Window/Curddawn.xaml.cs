using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KursFinal.Window;

public partial class Curddawn : ContentPage
{
    private bool isDarkTheme = false;
    private readonly List<MealPlanDay> mealPlanDays;

    public Curddawn()
    {
        InitializeComponent();
        mealPlanDays = GenerateMealPlan();
        LoadMealPlan();
        AnimatePlanets();
    }

    private List<MealPlanDay> GenerateMealPlan()
    {
        var list = new List<MealPlanDay>();

        string[] breakfasts = {
        "Творог + мед 150г", "Йогурт + ягоды 150г", "Смузи 200мл", "Творожная запеканка 150г", "Йогурт с гранолой 150г",
        "Творог + фрукты 150г", "Смузи боул 200г", "Йогурт + орехи 150г", "Творожный крем 150г", "Смузи 200мл",
        "Творог + ягоды 150г", "Йогурт 150г", "Смузи 200мл", "Творожная запеканка 150г", "Йогурт + гранола 150г",
        "Творог + фрукты 150г", "Смузи боул 200г", "Йогурт + орехи 150г", "Творожный крем 150г", "Смузи 200мл",
        "Творог + мед 150г", "Йогурт + ягоды 150г", "Смузи 200мл", "Творожная запеканка 150г", "Йогурт с гранолой 150г",
        "Творог + фрукты 150г", "Смузи боул 200г", "Йогурт + орехи 150г", "Творожный крем 150г", "Смузи 200мл"
    };

        string[] lunches = {
        "Индейка + салат 180г", "Лосось + овощи 180г", "Курица + брокколи 200г", "Рыба + салат 180г", "Индейка + овощи 180г",
        "Лосось + салат 180г", "Курица + овощи 200г", "Рыба + брокколи 180г", "Индейка + салат 180г", "Лосось + овощи 180г",
        "Курица + брокколи 200г", "Рыба + салат 180г", "Индейка + овощи 180г", "Лосось + овощи 180г", "Курица + салат 200г",
        "Рыба + брокколи 180г", "Индейка + овощи 180г", "Лосось + салат 180г", "Курица + овощи 200г", "Рыба + салат 180г",
        "Индейка + брокколи 180г", "Лосось + овощи 180г", "Курица + салат 200г", "Рыба + брокколи 180г", "Индейка + овощи 180г",
        "Лосось + салат 180г", "Курица + овощи 200г", "Рыба + брокколи 180г", "Индейка + салат 180г", "Лосось + овощи 180г"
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
        "Фрукты 150г", "Йогурт 120г", "Смузи 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Смузи 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Смузи 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Смузи 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Смузи 200мл", "Орехи 30г", "Банан 100г",
        "Фрукты 150г", "Йогурт 120г", "Смузи 200мл", "Орехи 30г", "Банан 100г"
    };

        string[] dinners = {
        "Лосось + овощи 180г", "Индейка + салат 180г", "Курица + брокколи 200г", "Рыба + салат 180г", "Лосось + овощи 180г",
        "Курица + овощи 200г", "Индейка + салат 180г", "Рыба + брокколи 180г", "Лосось + овощи 180г", "Курица + брокколи 200г",
        "Индейка + салат 180г", "Рыба + овощи 180г", "Лосось + брокколи 180г", "Курица + салат 200г", "Индейка + овощи 180г",
        "Рыба + салат 180г", "Лосось + овощи 180г", "Курица + брокколи 200г", "Индейка + салат 180г", "Рыба + брокколи 180г",
        "Лосось + овощи 180г", "Курица + салат 200г", "Индейка + овощи 180г", "Рыба + брокколи 180г", "Лосось + овощи 180г",
        "Курица + брокколи 200г", "Индейка + салат 180г", "Рыба + овощи 180г", "Лосось + брокколи 180г", "Курица + салат 200г"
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

    private async void ThemeButton_OnClicked(object sender, EventArgs e)
    {
        isDarkTheme = !isDarkTheme;
        this.BackgroundColor = isDarkTheme ? Color.FromArgb("#1E1E1E") : Colors.White;

        HeaderFrame.BackgroundColor = isDarkTheme ? Color.FromArgb("#FF5722") : Color.FromArgb("#FF8A65");
        HeaderTitle.TextColor = isDarkTheme ? Colors.White : Colors.White;
        HeaderSubtitle.TextColor = isDarkTheme ? Colors.White : Color.FromArgb("#DDFFE0");

        foreach (var child in MealPlanStack.Children)
        {
            if (child is Frame f && f.Content is VerticalStackLayout layout)
            {
                f.BackgroundColor = isDarkTheme ? Color.FromArgb("#2E2E2E") : Colors.White;
                foreach (var lbl in layout.Children)
                    if (lbl is Label l) l.TextColor = isDarkTheme ? Colors.White : Colors.Black;
            }
        }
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
}
