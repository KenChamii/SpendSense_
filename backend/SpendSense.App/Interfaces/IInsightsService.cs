using SpendSense.App.DTOs.Insights;

namespace SpendSense.App.Interfaces;

public interface IInsightsService
{
    Task<InsightsResponse> AnalyzeAsync(int userId, int month, int year);
}