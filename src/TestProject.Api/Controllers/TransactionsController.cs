using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestProject.Api.Contracts;
using TestProject.Api.Security;
using TestProject.Application.Abstractions;
using TestProject.Application.Transactions;
using TestProject.Domain.Roles;

namespace TestProject.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public sealed class TransactionsController(ITransactionService transactionService) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateTransactionApiRequest request,
        CancellationToken cancellationToken)
    {
        var result = await transactionService.CreateAsync(
            new CreateTransactionRequest(
                request.Amount,
                request.Currency,
                request.Description,
                User.GetUserId()),
            cancellationToken);

        if (!result.Succeeded || result.Value is null)
        {
            return BadRequest(new { result.Error });
        }

        return Created($"/api/transactions/{result.Value.Id}", result.Value);
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateTransactionApiRequest request,
        CancellationToken cancellationToken)
    {
        var result = await transactionService.UpdateAsync(
            id,
            new UpdateTransactionRequest(
                request.Amount,
                request.Currency,
                request.Description,
                User.GetUserId()),
            cancellationToken);

        return result.Succeeded ? Ok(result.Value) : BadRequest(new { result.Error });
    }

}
