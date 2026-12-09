using MuseumAPI.Models;

namespace MuseumAPI.Config;

public enum AssetTyp { Foto, Audio, Video, Text, Model3D, Karte, Quiz }

public static class AssetDateiTyp
{
    public const long MaxGroesseBytes = 200L * 1024 * 1024; //200MB max

    //Dictionary: Endung --> (AssetTyp, ContentType)
    public static readonly Dictionary<string, (AssetTyp Typ, string ContentType)> Formate = new()
    {
        [".jpg"]  = (AssetTyp.Foto,   "image/jpeg"),
        [".png"]  = (AssetTyp.Foto,   "image/png"),
        [".glb"]  = (AssetTyp.Model3D,"model/gltf-binary"),
        [".gltf"] = (AssetTyp.Model3D,"model/gltf+json"),
        [".mp3"]  = (AssetTyp.Audio,  "audio/mpeg"),
        [".ogg"]  = (AssetTyp.Video,  "audio/ogg"),
        [".svg"]  = (AssetTyp.Karte,  "image/svg+xml"),
        [".txt"]  = (AssetTyp.Text,   "text/plain; charset=utf-8")
    };

    /*`TypVon` übersetzt ein Asset-Objekt (C#-Klasse wie `Audios`) in den passenden lesbaren Enum-Typnamen (`AssetTyp.Audio` → `"Audio"`).
     Sie wird im Endpoint `GET /api/assets/{exponatId}` aufgerufen, damit die JSON-Ausgabe `"typ": "Audio"` statt der Zahl `1` enthält.*/
    public static AssetTyp TypVon(Asset asset) => asset switch
    {
        Fotos => AssetTyp.Foto,
        Audios => AssetTyp.Audio,
        Videos => AssetTyp.Video,
        TextAsset => AssetTyp.Text,
        Models3D => AssetTyp.Model3D,
        _ => AssetTyp.Quiz
    };
}