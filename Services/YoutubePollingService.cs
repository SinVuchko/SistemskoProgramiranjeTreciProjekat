using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using Akka.Actor;
using YoutubeNerServer.Models;
using static YoutubeNerServer.Models.CommentMessage;

namespace YoutubeNerServer.Services;

public class YoutubePollingService
{
    private readonly IActorRef _manager;
    private readonly YoutubeApiClient _client;
    private readonly List<string> _videoIds;

    public YoutubePollingService(
        IActorRef manager,
        YoutubeApiClient client,
        List<string> videoIds)
    {
        _manager = manager;
        _client = client;
        _videoIds = videoIds;
    }

    public void Start()
    {
        Observable.Interval(TimeSpan.FromSeconds(30))
            .SubscribeOn(TaskPoolScheduler.Default)
            .SelectMany(_ => _videoIds.ToObservable())
            .SelectMany(videoId =>
                Observable.FromAsync(() => _client.GetCommentsAsync(videoId))
                    .Select(comments => new { VideoId = videoId, Comments = comments })
            )
            .ObserveOn(TaskPoolScheduler.Default)
            .Subscribe(result =>
            {
                if (result.Comments != null && result.Comments.Any())
                {
                    Logger.Log($"[Rx Tok] Emitujem {result.Comments.Count} komentara za Video ID: {result.VideoId} ka Akka sistemu.");

                    /*foreach (var comment in result.Comments)
                    {
                        _manager.Tell(new CommentMessage(result.VideoId, comment));
                    }*/
                    _manager.Tell(new CommentBatchMessage(result.VideoId, result.Comments));
                }
            },
            ex =>
            {
                Logger.Log($"[Rx Tok GREŠKA] Došlo je do greške u Rx strimu: {ex.Message}");
            });
    }
    public void AddVideoId(string videoId)
    {
        if (!_videoIds.Contains(videoId))
        {
            _videoIds.Add(videoId);
            Logger.Log($"[Rx Servis] Dodat novi Video ID za periodično praćenje: {videoId}");
        }
    }
}