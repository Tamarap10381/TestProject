using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestProject.Api.Security;
using TestProject.Application.Abstractions;
using TestProject.Application.Transactions;
using TestProject.Domain.Roles;

namespace TestProject.Api.Controllers;

[ApiController]
[Route("api/transactions/{transactionId:guid}/authorization")]
public sealed class TransactionAuthorizationsController(ITransactionService transactionService) : ControllerBase
{
    [Authorize(Roles = RoleNames.Controller)]
    [HttpPost]
    public async Task<IActionResult> Authorize(
        Guid transactionId,
        CancellationToken cancellationToken)
    {
        var result = await transactionService.AuthorizeAsync(
            transactionId,
            new AuthorizeTransactionRequest(User.GetUserId()),
            cancellationToken);

        return result.Succeeded ? Ok(result.Value) : BadRequest(new { result.Error });
    }
}
