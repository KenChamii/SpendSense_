namespace SpendSense.App.DTOs.Insights;

public class InsightsResponse
{
    public string Summary { get; set; } = string.Empty;
    public List<string> Observations { get; set; } = [];
    public List<string> Suggestions { get; set; } = [];
    public List<string> Positives { get; set; } = [];
    public List<BudgetAlert> BudgetAlerts { get; set; } = [];
    public string NetStatus { get; set; } = string.Empty;
}

public class BudgetAlert
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    public decimal SpentAmount { get; set; }
    public decimal OverBy { get; set; }
    public string Severity { get; set; } = string.Empty; // "warning" | "danger"
}