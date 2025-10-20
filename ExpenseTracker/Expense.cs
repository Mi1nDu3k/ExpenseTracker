using System;

public class Expense
{
    public int Id { get; set; }
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Category { get; set; } = "";

    public override string ToString()
    {
        return $"[{Id}] {Date:dd/MM/yyyy} - {Description} - {Amount:C} - Category: {Category}";
    }
}
