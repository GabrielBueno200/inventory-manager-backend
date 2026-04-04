using InventoryManager.Application.UseCases.Movements.ListMovements;
using InventoryManager.Application.UseCases.Movements.RegisterEntry;
using InventoryManager.Application.UseCases.Movements.RegisterExit;
using InventoryManager.Application.UseCases.Products.CreateProduct;
using InventoryManager.Application.UseCases.Products.DeleteProduct;
using InventoryManager.Application.UseCases.Products.GetProduct;
using InventoryManager.Application.UseCases.Products.ListProducts;
using InventoryManager.Application.UseCases.Products.UpdateProduct;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.WebAPI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManager.WebAPI.Controllers;

[ApiController]
[Route("products")]
public sealed class ProductsController(
    IListProducts listProducts,
    IGetProduct getProduct,
    ICreateProduct createProduct,
    IUpdateProduct updateProduct,
    IDeleteProduct deleteProduct,
    IRegisterEntry registerEntry,
    IRegisterExit registerExit,
    IListMovements listMovements) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? search,
        [FromQuery] string? state,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await listProducts.ExecuteAsync(new ListProductsInput(search, state, page, pageSize), ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id, CancellationToken ct)
    {
        var result = await getProduct.ExecuteAsync(id, ct);
        return result.ToActionResult(this);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductInput input, CancellationToken ct)
    {
        var result = await createProduct.ExecuteAsync(input, ct);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateProductBody body, CancellationToken ct)
    {
        var input = new UpdateProductInput(id, body.Name, body.Description, body.AccountIds);
        var result = await updateProduct.ExecuteAsync(input, ct);
        return result.ToActionResult(this);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var result = await deleteProduct.ExecuteAsync(id, ct);
        if (!result.IsSuccess)
        {
            return result.ErrorType == ResultErrorType.NotFound
                ? NotFound(new { message = result.ErrorMessage })
                : UnprocessableEntity(new { message = result.ErrorMessage });
        }

        return NoContent();
    }

    [HttpPost("{productId}/entries")]
    public async Task<IActionResult> RegisterEntry(string productId, [FromBody] RegisterEntryBody body, CancellationToken ct)
    {
        var input = new RegisterEntryInput(productId, body.Quantity, body.Notes);
        var result = await registerEntry.ExecuteAsync(input, ct);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpPost("{productId}/exits")]
    public async Task<IActionResult> RegisterExit(string productId, [FromBody] RegisterExitBody body, CancellationToken ct)
    {
        var input = new RegisterExitInput(productId, body.AccountId, body.Quantity, body.Notes);
        var result = await registerExit.ExecuteAsync(input, ct);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpGet("{productId}/movements")]
    public async Task<IActionResult> ListMovements(
        string productId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? type,
        [FromQuery] string? accountId,
        [FromQuery] string sortBy = "createdAt",
        [FromQuery] string sortOrder = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var input = new ListMovementsInput(productId, from, to, type, accountId, sortBy, sortOrder, page, pageSize);
        var result = await listMovements.ExecuteAsync(input, ct);
        return Ok(result);
    }
}

public record UpdateProductBody(string Name, string? Description, IEnumerable<string> AccountIds);
public record RegisterEntryBody(int Quantity, string? Notes);
public record RegisterExitBody(string AccountId, int Quantity, string? Notes);
