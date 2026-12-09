using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MuseumAPI.Models;

public class Quizfragen
{
    //Id für MongoDB
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = "";

    //Fragennummer für die App
    public int FragenNr { get; set; }

    //Zu welchem Exponat gehört die Quizfrage
    public string ExponatId { get; set; } = "";

    //Frage und Antwort
    public string Frage { get; set; } = "";
    public string[] Antworten { get; set; } = ["", "", "", ""];
    
    //Siehe KorrekteAntwort.cs für Enums 1-4
    [BsonRepresentation(BsonType.String)]
    public KorrekteAntwort Korrekt { get; set; }
}