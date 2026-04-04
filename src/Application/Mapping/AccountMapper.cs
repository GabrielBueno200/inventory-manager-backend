using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;

namespace InventoryManager.Application.Mapping;

public static class AccountMapper
{
    public static AccountOutput ToOutput(Account account) => new(account.Id, account.Name);
}
