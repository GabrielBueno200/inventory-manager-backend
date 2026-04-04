using InventoryManager.Domain.Entities;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;

namespace InventoryManager.Infrastructure.ClassMaps;

public static class ProductClassMap
{
    public static void Register()
    {
        BsonClassMap.RegisterClassMap<Product>(cm =>
        {
            cm.MapIdMember(c => c.Id).SetIdGenerator(StringObjectIdGenerator.Instance);
            cm.MapMember(c => c.Name);
            cm.MapMember(c => c.Description);
            cm.MapMember(c => c.ImageUrl);
            cm.MapMember(c => c.Quantity);
            cm.MapMember(c => c.AccountIds);
            cm.MapMember(c => c.LastEntryAt);
            cm.MapMember(c => c.LastExitAt);
        });
    }
}
