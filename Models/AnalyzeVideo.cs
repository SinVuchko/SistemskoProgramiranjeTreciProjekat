namespace YoutubeNerServer.Models;

public class AnalyzeVideo
{
    public string VideoId { get; }

    public AnalyzeVideo(string videoId)
    {
        VideoId = videoId;
    }
}