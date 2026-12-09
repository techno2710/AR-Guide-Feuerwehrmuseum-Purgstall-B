namespace MuseumAPI.Models;

public class TextAsset : Asset
{
    //String mit möglichen Absätzen
    public string[] Inhalt { get; set; } = [];
}