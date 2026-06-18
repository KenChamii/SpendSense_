using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SpendSense.App.DTOs.SavingsGoal;
using SpendSense.App.Interfaces;

namespace SpendSense.API.Controllers;

[ApiController]
[Route("api/savings-goals")]
[Authorize]
public class SavingsGoalsController : ControllerBase
{
    private readonly ISavingsGoalService _service;
    public SavingsGoalsController(ISavingsGoalService service) => _service = service;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync(UserId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SavingsGoalRequest request)
    {
        var id = await _service.CreateAsync(UserId, request);
        return Created($"/api/savings-goals/{id}", new { id });
    }

    [HttpPatch("{id}/add-funds")]
    public async Task<IActionResult> AddFunds(int id, [FromBody] AddFundsRequest request)
    {
        await _service.AddFundsAsync(id, UserId, request.Amount);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id, UserId);
        return NoContent();
    }
}