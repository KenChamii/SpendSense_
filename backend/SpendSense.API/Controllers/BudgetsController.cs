using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SpendSense.App.DTOs.Budget;
using SpendSense.App.Interfaces;

namespace SpendSense.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgets;
    public BudgetsController(IBudgetService budgets) => _budgets = budgets;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int month, [FromQuery] int year)
        => Ok(await _budgets.GetWithSpendingAsync(UserId, month, year));

    [HttpPost]
    public async Task<IActionResult> Set([FromBody] BudgetRequest request)
    {
        await _budgets.SetAsync(UserId, request);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _budgets.DeleteAsync(id, UserId);
        return NoContent();
    }
}