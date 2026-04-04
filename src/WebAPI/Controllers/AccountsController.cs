using InventoryManager.Application.UseCases.Accounts.CreateAccount;
using InventoryManager.Application.UseCases.Accounts.DeleteAccount;
using InventoryManager.Application.UseCases.Accounts.ListAccounts;
using InventoryManager.Application.UseCases.Accounts.UpdateAccount;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.WebAPI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManager.WebAPI.Controllers;

[ApiController]
[Route("accounts")]
public sealed class AccountsController(
    IListAccounts listAccounts,
    ICreateAccount createAccount,
    IUpdateAccount updateAccount,
    IDeleteAccount deleteAccount) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var result = await listAccounts.ExecuteAsync(ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountInput input, CancellationToken ct)
    {
        var result = await createAccount.ExecuteAsync(input, ct);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateAccountBody body, CancellationToken ct)
    {
        var result = await updateAccount.ExecuteAsync(new UpdateAccountInput(id, body.Name), ct);
        return result.ToActionResult(this);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var result = await deleteAccount.ExecuteAsync(id, ct);
        if (!result.IsSuccess)
        {
            return result.ErrorType == ResultErrorType.NotFound
                ? NotFound(new { message = result.ErrorMessage })
                : UnprocessableEntity(new { message = result.ErrorMessage });
        }

        return NoContent();
    }
}

public record UpdateAccountBody(string Name);
