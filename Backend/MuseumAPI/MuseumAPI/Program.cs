using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;
using MuseumAPI.Services;
using MongoDB.Bson;

var builder = WebApplication.CreateBuilder(args);

// MongoDB-Feldnamen camelCase mappen --> ansonsten bekommt man einen Error wegen falscher Benennung
var conventionPack = new ConventionPack { new CamelCaseElementNameConvention() };
ConventionRegistry.Register("camelCase", conventionPack, _ => true);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<AssetService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//Exponate ausgeben
app.MapGet("/api/exponate", async (AssetService service) =>
    Results.Ok(await service.GetExponate()));

//Exponate mit ID einzeln adressieren
app.MapGet("/api/exponate/{id}", async (string id, AssetService service) =>
{
    
    if (!ObjectId.TryParse(id, out _))
        return Results.BadRequest(new { error = "Ungültige Id – erwartet 24-stellige Hex-Zeichenkette" });
    
    var exponat = await service.GetExponat(id);
    return exponat is null
        ? Results.NotFound()
        : Results.Ok(exponat);
});

app.Run();