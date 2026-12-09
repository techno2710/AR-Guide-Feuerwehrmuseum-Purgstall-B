namespace MuseumAPI.Models;

public class Videos : Asset
{
    //Videolänge in Sekunden
    public TimeSpan Laenge { get; set; }
}