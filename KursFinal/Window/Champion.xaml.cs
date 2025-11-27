using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KursFinal.Window;

public partial class Champion : ContentPage
{
    private bool isDarkTheme = false;
    private readonly List<MealPlanDay> mealPlanDays;

    public Champion()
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
        "Овсянка + ягоды 100г", "Омлет с овощами 180г", "Протеиновый смузи 250мл", "Фриттата 150г", "Яйца пашот 180г",
        "Овсянка + банан 100г", "Протеиновый йогурт 200г", "Творог 150г", "Блины с ягодами 120г", "Смузи боул 200г",
        "Омлет с шпинатом 180г", "Овсянка + орехи 100г", "Протеиновый коктейль 250мл", "Яйца + авокадо 180г", "Фриттата с овощами 150г",
        "Блины с бананом 120г", "Творог с ягодами 150г", "Протеиновый шейк 250мл", "Овсянка + фрукты 100г", "Омлет 180г",
        "Смузи 200мл", "Творог 150г", "Яйца пашот 180г", "Овсянка с медом 100г", "Фриттата 150г",
        "Протеиновый йогурт 200г", "Блины 120г", "Смузи боул 200г", "Овсянка + ягоды 100г", "Омлет 180г"
    };

    string[] lunches = {
        "Курица + рис 200г", "Рыба + овощи 180г", "Карри с курицей 200г", "Индейка + салат 200г", "Лосось + брокколи 180г",
        "Стейк + овощи 220г", "Курица + киноа 200г", "Рыба + картофель 180г", "Карри с рыбой 180г", "Индейка + салат 200г",
        "Куриное филе + овощи 200г", "Гречка + рыба 200г", "Стейк + салат 180г", "Рагу овощное 200г", "Лосось + спаржа 180г",
        "Карри с курицей 200г", "Курица + брокколи 200г", "Рыба + овощи 180г", "Индейка + картофель 200г", "Стейк + овощи 220г",
        "Курица + рис 200г", "Гречка + овощи 200г", "Лосось + салат 180г", "Карри с рыбой 180г", "Рагу овощное 200г",
        "Курица + киноа 200г", "Стейк + салат 180г", "Рыба + овощи 180г", "Курица + рис 200г", "Индейка + салат 200г"
    };

    string[] snacks1 = {
        "Батончик протеиновый 50г", "Орехи 30г", "Яблоки 150г", "Миндаль 30г", "Банан 100г",
        "Йогурт 120г", "Протеиновый шейк 200мл", "Фрукты 150г", "Смузи 150мл", "Мюсли с йогуртом 100г",
        "Орехи 30г", "Батончик протеиновый 50г", "Яблоки 150г", "Миндаль 30г", "Банан 100г",
        "Йогурт 120г", "Протеиновый шейк 200мл", "Фрукты 150г", "Смузи 150мл", "Мюсли с йогуртом 100г",
        "Орехи 30г", "Батончик протеиновый 50г", "Яблоки 150г", "Миндаль 30г", "Банан 100г",
        "Йогурт 120г", "Протеиновый шейк 200мл", "Фрукты 150г", "Смузи 150мл", "Мюсли с йогуртом 100г"
    };

    string[] snacks2 = {
        "Фрукты 150г", "Миндаль 30г", "Протеиновый шейк 200мл", "Банан 100г", "Йогурт 100г",
        "Смузи 150мл", "Мюсли 50г", "Фрукты + орехи 120г", "Батончик протеиновый 50г", "Яблоки 150г",
        "Фрукты 150г", "Миндаль 30г", "Протеиновый шейк 200мл", "Банан 100г", "Йогурт 100г",
        "Смузи 150мл", "Мюсли 50г", "Фрукты + орехи 120г", "Батончик протеиновый 50г", "Яблоки 150г",
        "Фрукты 150г", "Миндаль 30г", "Протеиновый шейк 200мл", "Банан 100г", "Йогурт 100г",
        "Смузи 150мл", "Мюсли 50г", "Фрукты + орехи 120г", "Батончик протеиновый 50г", "Яблоки 150г"
    };

    string[] dinners = {
        "Лосось + овощи 180г", "Гречка + курица 200г", "Салат с тунцом 150г", "Карри с рыбой 180г", "Индейка + овощи 200г",
        "Рагу овощное 200г", "Стейк + салат 180г", "Лосось + овощи 180г", "Гречка + курица 200г", "Салат с тунцом 150г",
        "Карри с рыбой 180г", "Индейка + овощи 200г", "Рагу овощное 200г", "Стейк + салат 180г", "Лосось + овощи 180г",
        "Гречка + курица 200г", "Салат с тунцом 150г", "Карри с рыбой 180г", "Индейка + овощи 200г", "Рагу овощное 200г",
        "Стейк + салат 180г", "Лосось + овощи 180г", "Гречка + курица 200г", "Салат с тунцом 150г", "Карри с рыбой 180г",
        "Индейка + овощи 200г", "Рагу овощное 200г", "Стейк + салат 180г", "Лосось + овощи 180г", "Гречка + курица 200г"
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
        await Task.Delay(index * 120); // замедленная анимация
        await frame.FadeTo(1, 600);
        await frame.TranslateTo(0, 0, 600);
    }

    private async void ThemeButton_OnClicked(object sender, EventArgs e)
    {
        isDarkTheme = !isDarkTheme;
        this.BackgroundColor = isDarkTheme ? Color.FromArgb("#1E1E1E") : Colors.White;

        HeaderFrame.BackgroundColor = isDarkTheme ? Color.FromArgb("#0277BD") : Color.FromArgb("#4CAF50");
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
