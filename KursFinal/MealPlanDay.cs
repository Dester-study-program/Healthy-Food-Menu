using Microsoft.Maui.Graphics;

namespace KursFinal
{
    public class MealPlanDay
    {
        public int Number { get; set; }
        public string Breakfast { get; set; }
        public string Snack1 { get; set; }
        public string Lunch { get; set; }
        public string Snack2 { get; set; }
        public string Dinner { get; set; }

        public Color FrameBackground { get; set; } = Colors.White;
        public Color TextColor { get; set; } = Colors.Black;

        public MealPlanDay(int number, string breakfast, string snack1, string lunch, string snack2, string dinner)
        {
            Number = number;
            Breakfast = breakfast;
            Snack1 = snack1;
            Lunch = lunch;
            Snack2 = snack2;
            Dinner = dinner;
        }
    }
}
