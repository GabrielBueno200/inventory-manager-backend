using InventoryManager.Application.UseCases.Parameters.ListParameters;
using InventoryManager.Application.UseCases.Parameters.UpdateParameter;
using InventoryManager.WebAPI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManager.WebAPI.Controllers;

[ApiController]
[Route("parameters")]
public sealed class ParametersController(
    IListParameters listParameters,
    IUpdateParameter updateParameter) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var result = await listParameters.ExecuteAsync(ct);
        return Ok(result);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateParameterBody body, CancellationToken ct)
    {
        var input = new UpdateParameterInput(id, body.Value, body.Color);
        var result = await updateParameter.ExecuteAsync(input, ct);
        return result.ToActionResult(this);
    }
}

public record UpdateParameterBody(int? Value, string? Color);
