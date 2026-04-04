using InventoryManager.CrossCutting.Outputs;
using InventoryManager.Domain.Entities;

namespace InventoryManager.Application.Mapping;

public static class AccountMapper
{
    extension(Account account)
    {
        public AccountOutput ToOutput() => new(account.Id, account.Name);
    }
}
