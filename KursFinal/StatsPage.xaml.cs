using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KursFinal;

public partial class StatsPage : ContentPage
{
    private readonly Dictionary<string, (int calories, int protein, int fat, int carbs)> menus =
        new Dictionary<string, (int, int, int, int)>
    {
        { "Buckwheatfitness", (35870 / 30, 2368 / 30, 1206 / 30, 3036 / 30) }, // Среднее на день
        { "Champion", (35520 / 30, 2255 / 30, 1265 / 30, 3064 / 30) },
        { "Curddawn", (36600 / 30, 2760 / 30, 990 / 30, 3240 / 30) }
    };

    private (int calories, int protein, int fat, int carbs) selectedMenu;
    private double activityMultiplier = 1.2;
    private Color activityColor = Colors.Gray;
    private string activityIcon = "🚶";

    public StatsPage()
    {
        InitializeComponent();
        menuPicker.ItemsSource = new List<string> { "Buckwheatfitness", "Champion", "Curddawn" };
        activityPicker.SelectedIndex = 0;
        selectedMenu = menus["Buckwheatfitness"];
        UpdateDailyStats();
    }

    private void OnMenuSelected(object? sender, EventArgs? e)
    {
        if (menuPicker.SelectedItem != null)
        {
            string menuName = menuPicker.SelectedItem.ToString();
            selectedMenu = menus[menuName];
            UpdateDailyStats();
        }
    }

    private void OnActivitySelected(object? sender, EventArgs? e)
    {
        switch (activityPicker.SelectedIndex)
        {
            case 0:
                activityMultiplier = 1.2;
                activityColor = Colors.Gray;
                activityIcon = "🛋";
                activityDescriptionLabel.Text = $"{activityIcon} Малоподвижный:\nСидячая работа, минимум движений, редкие прогулки.";
                break;
            case 1:
                activityMultiplier = 1.375;
                activityColor = Colors.LightGreen;
                activityIcon = "🚶";
                activityDescriptionLabel.Text = $"{activityIcon} Лёгкая активность:\nПрогулки 20–30 минут 1–3 раза в неделю, лёгкая йога, растяжка.";
                break;
            case 2:
                activityMultiplier = 1.55;
                activityColor = Colors.Orange;
                activityIcon = "🏃";
                activityDescriptionLabel.Text = $"{activityIcon} Умеренная активность:\nБег 20–40 минут 3–5 раз в неделю, плавание, силовые средней интенсивности.";
                break;
            case 3:
                activityMultiplier = 1.725;
                activityColor = Colors.Red;
                activityIcon = "🏋️";
                activityDescriptionLabel.Text = $"{activityIcon} Интенсивные тренировки:\nЕжедневные HIIT, силовые, бег, спортивные игры высокой интенсивности.";
                break;
            default:
                activityMultiplier = 1.2;
                activityColor = Colors.Gray;
                activityIcon = "🚶";
                activityDescriptionLabel.Text = "Описание активности...";
                break;
        }

        activityDescriptionLabel.TextColor = activityColor;
        UpdateDailyStats();
    }

    private void UpdateDailyStats()
    {
        caloriesLabel.Text = $"Калории: {selectedMenu.calories} ккал";
        proteinLabel.Text = $"Белки: {selectedMenu.protein} г";
        fatLabel.Text = $"Жиры: {selectedMenu.fat} г";
        carbsLabel.Text = $"Углеводы: {selectedMenu.carbs} г";

        double bmi = CalculateBMI(UserData.Weight, UserData.Height / 100.0);
        bmiLabel.Text = $"BMI: {bmi:F1} ({GetBMICategory(bmi)})";

        waterLabel.Text = $"Вода: {CalculateWaterIntake(UserData.Weight)} л/день";
        activityLabel.Text = $"Рекомендуемая ходьба: {CalculateSteps(UserData.Weight)} шагов/день";

        weightChangeLabel.Text = "-";
    }

    private async void OnCalculate30DaysClicked(object? sender, EventArgs? e)
    {
        await Task.Run(async () =>
        {
            double bmr = 10 * UserData.Weight + 6.25 * UserData.Height - 5 * UserData.Age + 5;
            double totalDailyCalories = bmr * activityMultiplier;
            double dailySurplus = selectedMenu.calories - totalDailyCalories;
            double totalWeightChange = dailySurplus * 30 / 7700.0;

            int totalCalories = selectedMenu.calories * 30;
            int totalProtein = selectedMenu.protein * 30;
            int totalFat = selectedMenu.fat * 30;
            int totalCarbs = selectedMenu.carbs * 30;

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await DisplayAlert("Расчёт на 30 дней",
                    $"Всего калорий: {totalCalories} ккал\n" +
                    $"Белки: {totalProtein} г\n" +
                    $"Жиры: {totalFat} г\n" +
                    $"Углеводы: {totalCarbs} г\n\n" +
                    $"Ожидаемое изменение веса: {totalWeightChange:F1} кг\n" +
                    $"Рекомендуемая вода: {CalculateWaterIntake(UserData.Weight)} л/день\n" +
                    $"Рекомендуемая ходьба: {CalculateSteps(UserData.Weight)} шагов/день\n" +
                    $"BMI: {CalculateBMI(UserData.Weight, UserData.Height / 100.0):F1} ({GetBMICategory(CalculateBMI(UserData.Weight, UserData.Height / 100.0))})",
                    "ОК");

                weightChangeLabel.Text = $"Изменение веса: {totalWeightChange:F1} кг";
            });
        });
    }

    private double CalculateBMI(double weight, double heightMeters) => weight / (heightMeters * heightMeters);

    private string GetBMICategory(double bmi)
    {
        if (bmi < 18.5) return "Недостаток веса";
        if (bmi < 25) return "Норма";
        if (bmi < 30) return "Избыточный вес";
        return "Ожирение";
    }

    private double CalculateWaterIntake(double weight) => Math.Round(weight * 0.03, 1);

    private int CalculateSteps(double weight) => (int)(weight * 30);
}
