using SpendSense.App.DTOs.Insights;
using SpendSense.App.Interfaces;

namespace SpendSense.App.Services;

public class InsightsService : IInsightsService
{
    private readonly ITransactionService _transactions;
    private readonly IBudgetService _budgets;

    public InsightsService(ITransactionService transactions, IBudgetService budgets)
    {
        _transactions = transactions;
        _budgets = budgets;
    }

    public async Task<InsightsResponse> AnalyzeAsync(int userId, int month, int year)
    {
        var transactions = await _transactions.GetMonthlyAsync(userId, month, year);
        var budgets = await _budgets.GetWithSpendingAsync(userId, month, year);
        var allTx = await _transactions.GetAllAsync(userId);

        var response = new InsightsResponse();
        var totalIncome = transactions.Where(t => t.Type == "income").Sum(t => t.Amount);
        var totalExpense = transactions.Where(t => t.Type == "expense").Sum(t => t.Amount);
        var net = totalIncome - totalExpense;
        var monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");

        if (!transactions.Any())
        {
            response.Summary = $"No transactions recorded for {monthName}. Start logging your income and expenses to get insights.";
            return response;
        }

        response.Summary = net >= 0
            ? $"In {monthName}, you earned {totalIncome:C} and spent {totalExpense:C}, leaving you with a positive balance of {net:C}."
            : $"In {monthName}, you earned {totalIncome:C} but spent {totalExpense:C}, resulting in a deficit of {Math.Abs(net):C}.";
        response.NetStatus = net >= 0 ? "positive" : "negative";

        foreach (var b in budgets.Where(b => b.Spent > b.Amount * 0.8m))
        {
            var overBy = b.Spent - b.Amount;
            response.BudgetAlerts.Add(new BudgetAlert
            {
                CategoryName = b.CategoryName,
                BudgetAmount = b.Amount,
                SpentAmount = b.Spent,
                OverBy = overBy,
                Severity = overBy > 0 ? "danger" : "warning"
            });
        }

        var expensesByCategory = transactions
            .Where(t => t.Type == "expense")
            .GroupBy(t => t.CategoryName)
            .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount) })
            .OrderByDescending(x => x.Total)
            .ToList();

        if (expensesByCategory.Any())
        {
            var top = expensesByCategory.First();
            var pct = totalExpense > 0 ? (top.Total / totalExpense * 100) : 0;
            response.Observations.Add(
                $"Your biggest expense category was {top.Category} at {top.Total:C} ({pct:F0}% of total spending).");
        }

        if (totalExpense > 0 && totalIncome > 0)
        {
            var savingsRate = net / totalIncome * 100;
            response.Observations.Add(savingsRate >= 20
                ? $"You saved {savingsRate:F0}% of your income this month — that is above the recommended 20% savings rate."
                : $"You saved {Math.Max(0, savingsRate):F0}% of your income this month. The recommended savings rate is at least 20%.");
        }

        var prevMonth = month == 1 ? 12 : month - 1;
        var prevYear = month == 1 ? year - 1 : year;
        var prevTx = allTx.Where(t =>
            t.Type == "expense" &&
            t.TransactionDate.Month == prevMonth &&
            t.TransactionDate.Year == prevYear).Sum(t => t.Amount);

        if (prevTx > 0)
        {
            var diff = totalExpense - prevTx;
            var diffPct = Math.Abs(diff) / prevTx * 100;
            response.Observations.Add(diff > 0
                ? $"You spent {diffPct:F0}% more than last month ({prevTx:C} vs {totalExpense:C})."
                : $"You spent {diffPct:F0}% less than last month — good progress! ({prevTx:C} vs {totalExpense:C})");
        }

        var highFreq = transactions
            .Where(t => t.Type == "expense")
            .GroupBy(t => t.CategoryName)
            .Where(g => g.Count() >= 10)
            .Select(g => new { g.Key, Count = g.Count() })
            .FirstOrDefault();

        if (highFreq != null)
            response.Observations.Add(
                $"You made {highFreq.Count} transactions in {highFreq.Key} this month — consider if any of these can be reduced or batched.");

        if (net < 0)
            response.Suggestions.Add(
                $"Your expenses exceeded your income by {Math.Abs(net):C}. Review your top spending categories and identify what can be cut next month.");

        var entertainmentSpend = transactions
            .Where(t => t.Type == "expense" && t.CategoryName.Contains("Entertainment"))
            .Sum(t => t.Amount);
        if (entertainmentSpend > totalExpense * 0.2m)
            response.Suggestions.Add(
                $"Entertainment spending ({entertainmentSpend:C}) is over 20% of your total expenses. Consider setting a stricter budget for this category.");

        var categoriesOverBudget = budgets.Where(b => b.Spent > b.Amount).ToList();
        if (categoriesOverBudget.Any())
            response.Suggestions.Add(
                $"You exceeded your budget in {categoriesOverBudget.Count} category/categories: {string.Join(", ", categoriesOverBudget.Select(b => b.CategoryName))}. Adjust these budgets or reduce spending next month.");

        if (!budgets.Any())
            response.Suggestions.Add(
                "You have no budgets set for this month. Setting category budgets helps you stay on track and unlock more detailed insights.");

        var recurringCount = transactions.Count(t => t.IsRecurring);
        if (recurringCount == 0 && transactions.Count > 5)
            response.Suggestions.Add(
                "Mark your regular bills as recurring transactions so SpendSense can help you track fixed vs variable spending.");

        if (net > 0)
            response.Positives.Add($"Great job — you had a positive balance of {net:C} this month!");

        var budgetsUnderControl = budgets.Where(b => b.Spent <= b.Amount).ToList();
        if (budgetsUnderControl.Any())
            response.Positives.Add(
                $"You stayed within budget in {budgetsUnderControl.Count} category/categories: {string.Join(", ", budgetsUnderControl.Select(b => b.CategoryName))}.");

        if (prevTx > 0 && totalExpense < prevTx)
            response.Positives.Add("You spent less than last month. Keep it up!");

        return response;
    }
}