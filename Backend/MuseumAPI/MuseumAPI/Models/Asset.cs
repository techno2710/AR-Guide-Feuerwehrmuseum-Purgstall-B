using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MuseumAPI.Models;

[BsonKnownTypes(typeof(Fotos), typeof(Audios), typeof(Videos), typeof(TextAsset), typeof(Models3D))]
public class Asset
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = "";

    public string ExponatId { get; set; } = "";
    public string OriginalName { get; set; } = "";
    public long Groesse { get; set; }
    public DateTime Erstellt { get; set; } = DateTime.UtcNow;
}