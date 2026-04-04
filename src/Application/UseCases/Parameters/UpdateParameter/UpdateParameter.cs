
using FluentValidation;

using InventoryManager.Application.Mapping;
using InventoryManager.CrossCutting.Outputs;
using InventoryManager.CrossCutting.Abstractions;
using InventoryManager.Domain.Interfaces;

namespace InventoryManager.Application.UseCases.Parameters.UpdateParameter;

public sealed class UpdateParameter(IStockParameterRepository repository, IValidator<UpdateParameterInput> validator) : IUpdateParameter
{
    public async Task<Result<ParameterOutput>> ExecuteAsync(UpdateParameterInput input, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(input, ct);
        if (!validation.IsValid)
        {
            return Result<ParameterOutput>.ValidationError(validation.Errors[0].ErrorMessage);
        }

        var parameter = await repository.GetByIdAsync(input.Id, ct);
        if (parameter is null)
        {
            return Result<ParameterOutput>.NotFound(UpdateParameterConstants.NotFound);
        }

        if (input.Value.HasValue)
        {
            parameter.UpdateValue(input.Value.Value);
        }

        if (input.Color is not null)
        {
            parameter.UpdateColor(input.Color);
        }

        var updated = await repository.UpdateAsync(parameter, ct);
        return Result<ParameterOutput>.Success(StockParameterMapper.ToOutput(updated));
    }
}
