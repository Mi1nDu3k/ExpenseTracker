using System;
using System.Collections.Generic;

public class BudgetManager
{
    private readonly Dictionary<int, decimal> monthlyBudgets = new();

    public void SetBudget(int month, decimal amount)
    {
        monthlyBudgets[month] = amount;
        Console.WriteLine($"Budget for month {month} set to {amount:C}");
    }

    public decimal GetBudget(int month)
    {
        return monthlyBudgets.ContainsKey(month) ? monthlyBudgets[month] : 0;
    }

    public void CheckBudget(int month, decimal totalSpent)
    {
        if (monthlyBudgets.TryGetValue(month, out decimal budget))
        {
            if (totalSpent > budget)
            {
                Console.WriteLine($"Warning: You exceeded the budget of {budget:C} for month {month}.");
            }
            else
            {
                Console.WriteLine($"You are within the budget for month {month}.");
            }
        }
    }
}
