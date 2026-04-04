using InventoryManager.Domain.Entities;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;

namespace InventoryManager.Infrastructure.ClassMaps;

public static class AccountClassMap
{
    public static void Register()
    {
        BsonClassMap.RegisterClassMap<Account>(cm =>
        {
            cm.MapIdMember(c => c.Id).SetIdGenerator(StringObjectIdGenerator.Instance);
            cm.MapMember(c => c.Name);
        });
    }
}
