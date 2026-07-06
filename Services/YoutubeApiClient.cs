using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;

namespace YoutubeNerServer.Services;

public class YoutubeApiClient
{
    private readonly YouTubeService _youtube;

    public YoutubeApiClient(string apiKey)
    {
        _youtube = new YouTubeService(new BaseClientService.Initializer
        {
            ApiKey = apiKey,
            ApplicationName = "YoutubeNerServer"
        });
    }

    public async Task<List<string>> GetCommentsAsync(string videoId)
    {
        var comments = new List<string>();

        var request = _youtube.CommentThreads.List("snippet");
        request.VideoId = videoId;
        request.MaxResults = 50;

        CommentThreadListResponse response = await request.ExecuteAsync();

        while (response.Items != null)
        {
            foreach (var item in response.Items)
            {
                var text = item.Snippet.TopLevelComment.Snippet.TextDisplay;

                if (!string.IsNullOrWhiteSpace(text))
                    comments.Add(text);
            }

            break;
        }

        return comments;
    }
}