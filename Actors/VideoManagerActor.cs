using Akka.Actor;
using YoutubeNerServer.Models;
using static YoutubeNerServer.Models.CommentMessage;

namespace YoutubeNerServer.Actors;

public class VideoManagerActor : ReceiveActor
{
    private readonly Dictionary<string, IActorRef> _videos
        = new();

    public VideoManagerActor()
    {
        Receive<CommentMessage>(msg =>
        {
            var child = GetOrCreateVideoActor(msg.VideoId);
            child.Tell(msg);
        });
        Receive<CommentBatchMessage>(msg =>
        {
            var videoActor = GetOrCreateVideoActor(msg.VideoId);
            videoActor.Forward(msg);
        });
        Receive<AnalyzeVideo>(msg =>
        {
            var child = GetOrCreateVideoActor(msg.VideoId);
            child.Forward(msg);
        });
    }

    private IActorRef GetOrCreateVideoActor(string videoId)
    {
        if (_videos.TryGetValue(videoId, out var actor))
            return actor;

        actor = Context.ActorOf(
            Props.Create(() => new VideoActor(videoId)),
            $"video-{videoId}"
        );

        _videos[videoId] = actor;
        return actor;
    }
}