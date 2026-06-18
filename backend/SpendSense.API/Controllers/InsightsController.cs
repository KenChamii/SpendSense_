using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SpendSense.App.Interfaces;

namespace SpendSense.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InsightsController : ControllerBase
{
    private readonly IInsightsService _insights;
    public InsightsController(IInsightsService insights) => _insights = insights;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("analyze")]
    public async Task<IActionResult> Analyze([FromQuery] int month, [FromQuery] int year)
        => Ok(await _insights.AnalyzeAsync(UserId, month, year));
}