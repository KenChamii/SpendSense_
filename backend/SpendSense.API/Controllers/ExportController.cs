using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SpendSense.App.Interfaces;

namespace SpendSense.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExportController : ControllerBase
{
    private readonly IExportService _export;
    public ExportController(IExportService export) => _export = export;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("transactions/csv")]
    public async Task<IActionResult> ExportCsv()
    {
        var bytes = await _export.ExportTransactionsCsvAsync(UserId);
        return File(bytes, "text/csv", $"transactions_{DateTime.Now:yyyyMMdd}.csv");
    }
}