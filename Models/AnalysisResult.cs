namespace YoutubeNerServer.Models;

public class AnalysisResult
{
    public string VideoId { get; set; }

    public int CommentCount { get; set; }

    public List<string> Entities { get; set; }
        = new();
}