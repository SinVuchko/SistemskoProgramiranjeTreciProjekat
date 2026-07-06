using Akka.Actor;
using YoutubeNerServer.Models;
using YoutubeNerServer.Services;

namespace YoutubeNerServer.Actors;

public class VideoActor : ReceiveActor
{
    private readonly VideoState _state;
    private readonly NERService _nerService;

    public VideoActor(string videoId)
    {
        _nerService = new NERService();
        _state = new VideoState
        {
            VideoId = videoId
        };

        Receive<CommentMessage>(msg =>
        {
            if (!_state.Comments.Contains(msg.Comment))
            {
                _state.Comments.Add(msg.Comment);

                _state.Entities = _nerService.ExtractEntities(_state.Comments);
            }
        });

        Receive<AnalyzeVideo>(_ =>
        {
            var result = new AnalysisResult
            {
                VideoId = _state.VideoId,
                CommentCount = _state.Comments.Count,
                Entities = new List<string>(_state.Entities)
            };

            Sender.Tell(result);
        });
    }
}