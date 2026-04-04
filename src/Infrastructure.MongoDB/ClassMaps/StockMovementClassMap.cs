using InventoryManager.Domain.Entities;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;

namespace InventoryManager.Infrastructure.ClassMaps;

public static class StockMovementClassMap
{
    public static void Register()
    {
        BsonClassMap.RegisterClassMap<StockMovement>(cm =>
        {
            cm.MapIdMember(c => c.Id).SetIdGenerator(StringObjectIdGenerator.Instance);
            cm.MapMember(c => c.ProductId);
            cm.MapMember(c => c.AccountId);
            cm.MapMember(c => c.Type);
            cm.MapMember(c => c.Quantity);
            cm.MapMember(c => c.Notes);
            cm.MapMember(c => c.CreatedAt);
            cm.MapMember(c => c.PreviousBalance);
            cm.MapMember(c => c.ResultingBalance);
        });
    }
}
