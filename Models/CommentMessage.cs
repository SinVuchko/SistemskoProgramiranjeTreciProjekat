namespace YoutubeNerServer.Models;

public class CommentMessage
{
    public string VideoId { get; }
    public string Comment { get; }

    /*public CommentMessage(
        string videoId,
        string comment)
    {
        VideoId = videoId;
        Comment = comment;
    }*/
    public record CommentBatchMessage(string VideoId, List<string> Comments);
}