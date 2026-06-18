namespace SpendSense.App.DTOs.SavingsGoal;

public class SavingsGoalRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public DateOnly? Deadline { get; set; }
}

public class AddFundsRequest
{
    public decimal Amount { get; set; }
}