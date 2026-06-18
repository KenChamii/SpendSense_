using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SpendSense.App.DTOs.Transaction;
using SpendSense.App.Interfaces;

namespace SpendSense.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactions;
    public TransactionsController(ITransactionService transactions) => _transactions = transactions;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _transactions.GetAllAsync(UserId));

    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthly([FromQuery] int month, [FromQuery] int year)
        => Ok(await _transactions.GetMonthlyAsync(UserId, month, year));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TransactionRequest request)
    {
        var id = await _transactions.AddAsync(UserId, request);
        return Created($"/api/transactions/{id}", new { id });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _transactions.DeleteAsync(id, UserId);
        return NoContent();
    }
}