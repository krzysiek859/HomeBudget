using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.ComponentModel;
using System.Globalization;

class Program
{
    static void Main()
    {
        BudgetManager budget = BudgetManager.LoadFromFile("budget.json");

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== Budżet domowy ===");
            Console.WriteLine("1. Dodaj przychód");
            Console.WriteLine("2. Dodaj wydatek");
            Console.WriteLine("3. Pokaż saldo");
            Console.WriteLine("4. Pokaż wszystkie wydatki");
            Console.WriteLine("5. Raport wydatków wg kategorii");
            Console.WriteLine("6. Zapisz dane");
            Console.WriteLine("7. Wczytaj dane");
            Console.WriteLine("8. Raport miesięczny");
            Console.WriteLine("9. Pokaż przychody");
            Console.WriteLine("10. Eksport danych do pliku CSV");
            Console.WriteLine("11. Wyjście");
            Console.WriteLine("TEST TEST TEST TEST");
            Console.Write("Wybierz opcję: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.Write("Podaj kwotę przychodu: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal income))
                    {
                        budget.AddIncome(income);
                        Console.WriteLine("Przychód dodany!");
                    }
                    else
                    {
                        Console.WriteLine("Błąd: nieprawidłowa kwota.");
                    }
                    break;

                case "2":
                    Console.Write("Podaj kwotę wydatku: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal expense))
                    {
                        Console.WriteLine("Wybierz kategorię:");
                        foreach (var cat in Enum.GetValues(typeof(ExpenseCategory)))
                        {
                            Console.WriteLine($"{(int)cat} - {cat}");
                        }

                        Console.Write("Twój wybór: ");
                        if (int.TryParse(Console.ReadLine(), out int catChoice) &&
                            Enum.IsDefined(typeof(ExpenseCategory), catChoice))
                        {
                            budget.AddExpense(expense, (ExpenseCategory)catChoice);
                            Console.WriteLine("Wydatek dodany!");
                        }
                        else
                        {
                            Console.WriteLine("Błąd: nieprawidłowa kategoria.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Błąd: nieprawidłowa kwota.");
                    }
                    break;

                case "3":
                    Console.WriteLine($"Aktualne saldo: {budget.GetBalance()} zł");
                    break;

                case "4":
                    budget.ShowExpenses();
                    break;

                case "5":
                    budget.ShowExpensesByCategory();
                    break;

                case "6":
                    budget.SaveToFile("budget.json");
                    Console.WriteLine("Dane zostały zapisane!");
                    break;

                case "7":
                    budget = BudgetManager.LoadFromFile("budget.json");
                    Console.WriteLine("Dane zostały wczytane!");
                    break;

                case "8":
                    Console.Write("Podaj rok");
                    int year = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Podaj miesiąc (1-12): ");
                    int month = int.Parse(Console.ReadLine() ?? "0");
                    budget.ShowMonthlyReport(year, month);
                    break;

                case "9":
                    budget.ShowIncomes();
                    break;

                case "10":
                    budget.ExportToCsv("budget.CSV");
                    break;

                case "11":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Nie ma takiej opcji.");
                    break;
            }
        }
    }
}

enum ExpenseCategory
{
    ZakupySpożywcze = 1,
    Paliwo = 2,
    Media = 3,
    Atrakcje = 4,
    Prąd = 5,
    Woda = 6
}

class Expense
{


    public decimal Amount { get; set; }
    public ExpenseCategory Category { get; set; }
    public DateTime Date { get; set; }

    public Expense(decimal amount, ExpenseCategory category)
    {
        Amount = amount;
        Category = category;
        Date = DateTime.Now;
    }
}

class Income
{
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }

    public Income(decimal amount)
    {
        Amount = amount;
        Date = DateTime.Now;
    }
}



class BudgetManager
{
    public List<Income> incomes { get; set; } = new List<Income>();
    public List<Expense> expenses { get; set; } = new List<Expense>();

    public void AddIncome(decimal amount) => incomes.Add(new Income(amount));

    public void AddExpense(decimal amount, ExpenseCategory category) =>
        expenses.Add(new Expense(amount, category));

    public decimal GetBalance()
    {
        decimal totalIncome = 0, totalExpense = 0;
        foreach (var i in incomes) totalIncome += i.Amount;
        foreach (var e in expenses) totalExpense += e.Amount;
        return totalIncome - totalExpense;
    }

    public void ShowIncomes()
    {
        Console.WriteLine("\n=== Lista przychodów ===");
        if (incomes.Count == 0)
        {
            Console.WriteLine("Brak przychodów.");
            return;
        }

        foreach (var i in incomes)
        {
            Console.WriteLine($"{i.Amount} PLN ({i.Date.ToShortDateString()})");
        }
    }

    public void ShowExpenses()
    {
        Console.WriteLine("\n=== Lista wydatków ===");
        if (expenses.Count == 0)
        {
            Console.WriteLine("Brak wydatków.");
            return;
        }

        foreach (var e in expenses)
            Console.WriteLine($"{e.Amount} PLN - {e.Category} ({e.Date.ToShortDateString()})");
    }

    public void ShowExpensesByCategory()
    {
        Console.WriteLine("\n=== Raport wydatków wg kategorii ===");
        if (expenses.Count == 0)
        {
            Console.WriteLine("Brak wydatków.");
            return;
        }

        Dictionary<ExpenseCategory, decimal> sums = new();
        foreach (ExpenseCategory cat in Enum.GetValues(typeof(ExpenseCategory)))
            sums[cat] = 0;

        decimal totalExpenses = 0;
        foreach (var e in expenses)
        {
            sums[e.Category] += e.Amount;
            totalExpenses += e.Amount;
        }

        foreach (var kvp in sums)
        {
            if (kvp.Value > 0)
            {
                decimal percent = (kvp.Value / totalExpenses) * 100;
                Console.WriteLine($"{kvp.Key}: {kvp.Value} PLN ({percent:F2}%)");
            }
        }

        Console.WriteLine($"Łączne wydatki: {totalExpenses} PLN");
    }

    public void SaveToFile(string filename)
    {
        string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filename, json);
        Console.WriteLine($"Dane zapisane do pliku {filename}");
    }

    public static BudgetManager LoadFromFile(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("Plik nie istnieje – tworzę nowy budżet.");
            return new BudgetManager();
        }

        string json = File.ReadAllText(filename);
        return JsonSerializer.Deserialize<BudgetManager>(json) ?? new BudgetManager();
    }

    public void ShowMonthlyReport(int year, int month)
    {
        Console.WriteLine($"\n=== Raport {month:D2}/{year} ===");

        var monthlyIncomes = new List<Income>();

        var monthlyExpenses = new List<Expense>();

        monthlyIncomes.AddRange(incomes);

        foreach (var e in expenses)
        {
            if (e.Date.Year == year && e.Date.Month == month)
            {
                monthlyExpenses.Add(e);
            }
        }

        decimal incomeSum = 0;
        foreach (var i in monthlyIncomes) incomeSum += i.Amount;

        decimal expenseSum = 0;
        foreach (var e in monthlyExpenses) expenseSum += e.Amount;

        Console.WriteLine("\n--- Przychody ---");
        if (monthlyIncomes.Count == 0) Console.WriteLine("Brak przychodów w tym miesiącu.");
        foreach (var i in monthlyIncomes)
        {
            Console.WriteLine($"{i.Amount} PLN ({i.Date.ToShortDateString()})");
        }


        Console.WriteLine("\n--- Wydatki ---");
        if (monthlyExpenses.Count == 0) Console.WriteLine("Brak wydatków w tym miesiącu.");
        foreach (var e in monthlyExpenses)
        {
            Console.WriteLine($"{e.Amount} PLN - {e.Category} ({e.Date.ToShortDateString()})");
        }

        Console.WriteLine("\n--- Podsumowanie ---");
        Console.WriteLine($"Przychody: {incomeSum} PLN");
        Console.WriteLine($"Wydatki:   {expenseSum} PLN");
        Console.WriteLine($"Bilans:    {incomeSum - expenseSum} PLN");
    }

    public void ExportToCsv(string filePath)
    {
        using (var writer = new StreamWriter(filePath))
        {

            writer.WriteLine("Data,Kategoria,Typ,Kwota");

            foreach (var i in incomes)
            {
                writer.WriteLine($"{i.Date.ToString("yyyy-MM-dd")}, Przychód,Przychód,{i.Amount.ToString(CultureInfo.InstalledUICulture)}");
            }

            foreach (var e in expenses)
            {
                writer.WriteLine($"{e.Date.ToString("yyyy-MM-dd")},{e.Category},Wydatek,{e.Amount.ToString(CultureInfo.InvariantCulture)}");
            }
        }

        Console.WriteLine($"Dane wyeksportowane do pliku: {filePath}");
    }

    
}

    

