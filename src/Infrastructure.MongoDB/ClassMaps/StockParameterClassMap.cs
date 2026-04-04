using InventoryManager.Domain.Entities;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;

namespace InventoryManager.Infrastructure.ClassMaps;

public static class StockParameterClassMap
{
    public static void Register()
    {
        BsonClassMap.RegisterClassMap<StockParameter>(cm =>
        {
            cm.MapIdMember(c => c.Id).SetIdGenerator(StringObjectIdGenerator.Instance);
            cm.MapMember(c => c.Name);
            cm.MapMember(c => c.Value);
            cm.MapMember(c => c.Color);
        });
    }
}
