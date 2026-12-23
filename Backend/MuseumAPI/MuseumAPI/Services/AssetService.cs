using MongoDB.Driver;
using MuseumAPI.Models;

namespace MuseumAPI.Services;

//Diese Klasse ist die Verbindung zur Datenbank
public class AssetService
{
    private readonly IMongoCollection<Exponat> _exponate;

    public AssetService(IConfiguration config)
    {
        var client = new MongoClient(config["Mongo:ConnectionString"]);
        _exponate = client.GetDatabase("museum").GetCollection<Exponat>("exponate");
    }

    public Task<List<Exponat>> GetExponate() =>
        _exponate.Find(_ => true).ToListAsync();
    
    public Task<Exponat?> GetExponat(string id) =>
        _exponate.Find(e => e.Id == id).FirstOrDefaultAsync();
}