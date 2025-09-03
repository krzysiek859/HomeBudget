using Avalonia.Controls;
using System;
using System.Linq;
using BudgetManager;

namespace BudgetGui;

public partial class MainWindow : Window
{
    private BudgetManager _budget = BudgetManager.LoadFromFile("budget.json");

    public MainWindow()
    {
        InitializeComponent();
        AddButton.Click += OnAddExpense;
        RefreshList();
    }

    private void OnAddExpense(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (decimal.TryParse(AmountBox.Text, out decimal amount))
        {
            var selected = (CategoryBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (!string.IsNullOrEmpty(selected))
            {
                _budget.AddExpense(amount, selected);
                _budget.SaveToFile("budget.json");
                RefreshList();
                AmountBox.Text = "";
                CategoryBox.SelectedIndex = -1;
            }
        }
    }

    private void RefreshList()
    {
        ExpenseList.Items = _budget.Expenses
            .Select(e => $"{e.Date:yyyy-MM-dd} {e.Category} - {e.Amount} PLN")
            .ToList();
    }
}
