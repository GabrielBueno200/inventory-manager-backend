
using InventoryManager.Domain.Entities;

namespace InventoryManager.Application.Mapping;

public record AccountOutput(string Id, string Name);

public static class AccountMapper
{
    public static AccountOutput ToOutput(Account account) => new(account.Id, account.Name);
}
