namespace SpendSense.App.Models;

public class SavingsGoal
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal SavedAmount { get; set; }
    public DateOnly? Deadline { get; set; }
    public bool IsCompleted { get; set; }
    public decimal ProgressPercent => TargetAmount > 0
        ? Math.Min(100, (SavedAmount / TargetAmount) * 100) : 0;
}