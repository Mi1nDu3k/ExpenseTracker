using System;

class Program
{
    static void Main()
    {
        var expenseManager = new ExpenseManager();
        var budgetManager = new BudgetManager();

        while (true)
        {
            Console.WriteLine("\n=== Expense Tracker Menu ===");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. Update Expense");
            Console.WriteLine("3. Delete Expense");
            Console.WriteLine("4. View All Expenses");
            Console.WriteLine("5. View Total Summary");
            Console.WriteLine("6. View Monthly Summary");
            Console.WriteLine("7. Filter by Category");
            Console.WriteLine("8. Set Monthly Budget");
            Console.WriteLine("9. Export to CSV");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.Write("Enter description: ");
                    string desc = Console.ReadLine() ?? "";
                    Console.Write("Enter amount: ");
                    decimal amt = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Enter category: ");
                    string cat = Console.ReadLine() ?? "";
                    expenseManager.AddExpense(desc, amt, cat);
                    budgetManager.CheckBudget(DateTime.Now.Month, expenseManager.GetTotalForMonth(DateTime.Now.Month));
                    break;

                case "2":
                    Console.Write("Enter expense ID to update: ");
                    int uid = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("New description: ");
                    string udesc = Console.ReadLine() ?? "";
                    Console.Write("New amount: ");
                    decimal uamt = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("New category: ");
                    string ucat = Console.ReadLine() ?? "";
                    expenseManager.UpdateExpense(uid, udesc, uamt, ucat);
                    break;

                case "3":
                    Console.Write("Enter expense ID to delete: ");
                    int did = int.Parse(Console.ReadLine() ?? "0");
                    expenseManager.DeleteExpense(did);
                    break;

                case "4":
                    expenseManager.ViewAllExpenses();
                    break;

                case "5":
                    expenseManager.ViewSummary();
                    break;

                case "6":
                    Console.Write("Enter month number (1-12): ");
                    int month = int.Parse(Console.ReadLine() ?? "0");
                    expenseManager.ViewMonthlySummary(month);
                    break;

                case "7":
                    Console.Write("Enter category to filter: ");
                    string fcat = Console.ReadLine() ?? "";
                    expenseManager.FilterByCategory(fcat);
                    break;

                case "8":
                    Console.Write("Enter month number (1-12): ");
                    int bmonth = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Enter budget amount: ");
                    decimal bamt = decimal.Parse(Console.ReadLine() ?? "0");
                    budgetManager.SetBudget(bmonth, bamt);
                    break;

                case "9":
                    expenseManager.ExportToCsv("Expenses.csv");
                    break;

                case "0":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
