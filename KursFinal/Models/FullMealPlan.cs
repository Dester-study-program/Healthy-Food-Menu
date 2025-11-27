namespace KursFinal.Models;
using System.Collections.Generic;

public class FullMealPlan
{
    public string PlanName { get; set; }
    public List<MealPlanDay> Days { get; set; }
}