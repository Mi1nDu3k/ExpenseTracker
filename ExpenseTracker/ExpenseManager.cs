using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class ExpenseManager
{
    private readonly List<Expense> expenses = new();
    private int currentId = 1;

    public void AddExpense(string description, decimal amount, string category)
    {
        expenses.Add(new Expense
        {
            Id = currentId++,
            Description = description,
            Amount = amount,
            Date = DateTime.Now,
            Category = category
        });
        Console.WriteLine("Expense added successfully.");
    }

    public void UpdateExpense(int id, string newDescription, decimal newAmount, string newCategory)
    {
        var expense = expenses.FirstOrDefault(e => e.Id == id);
        if (expense != null)
        {
            expense.Description = newDescription;
            expense.Amount = newAmount;
            expense.Category = newCategory;
            Console.WriteLine("Expense updated.");
        }
        else
        {
            Console.WriteLine("Expense not found.");
        }
    }

    public void DeleteExpense(int id)
    {
        var expense = expenses.FirstOrDefault(e => e.Id == id);
        if (expense != null)
        {
            expenses.Remove(expense);
            Console.WriteLine("Expense deleted.");
        }
        else
        {
            Console.WriteLine("Expense not found.");
        }
    }

    public void ViewAllExpenses()
    {
        if (!expenses.Any())
        {
            Console.WriteLine("No expenses found.");
            return;
        }

        Console.WriteLine("\nAll Expenses:");
        foreach (var expense in expenses)
        {
            Console.WriteLine(expense);
        }
    }

    public void ViewSummary()
    {
        decimal total = expenses.Sum(e => e.Amount);
        Console.WriteLine($"Total Expenses: {total:C}");
    }

    public void ViewMonthlySummary(int month)
    {
        var monthExpenses = expenses.Where(e => e.Date.Month == month && e.Date.Year == DateTime.Now.Year).ToList();
        decimal total = monthExpenses.Sum(e => e.Amount);

        Console.WriteLine($"\nSummary for {month}/{DateTime.Now.Year}:");
        foreach (var expense in monthExpenses)
        {
            Console.WriteLine(expense);
        }
        Console.WriteLine($"Total for month: {total:C}");
    }

    public void FilterByCategory(string category)
    {
        var filtered = expenses.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!filtered.Any())
        {
            Console.WriteLine($"No expenses found for category '{category}'.");
            return;
        }

        Console.WriteLine($"\nExpenses in category '{category}':");
        foreach (var expense in filtered)
        {
            Console.WriteLine(expense);
        }
        Console.WriteLine($"Total: {filtered.Sum(e => e.Amount):C}");
    }

    public decimal GetTotalForMonth(int month)
    {
        return expenses.Where(e => e.Date.Month == month && e.Date.Year == DateTime.Now.Year).Sum(e => e.Amount);
    }

    public void ExportToCsv(string filePath)
    {
        using var writer = new StreamWriter(filePath);
        writer.WriteLine("Id,Description,Amount,Date,Category");
        foreach (var e in expenses)
        {
            writer.WriteLine($"{e.Id},{e.Description},{e.Amount},{e.Date:yyyy-MM-dd},{e.Category}");
        }
        Console.WriteLine($"Expenses exported to: {filePath}");
    }
}
