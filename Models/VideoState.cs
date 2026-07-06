namespace YoutubeNerServer.Models;

public class VideoState
{
    public string VideoId { get; set; }

    public List<string> Comments { get; set; }
        = new();

    public List<string> Entities { get; set; }
        = new();
}