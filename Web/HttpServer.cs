using Akka.Actor;
using System.Net;
using System.Text;
using YoutubeNerServer.Models;
using YoutubeNerServer.Services;

namespace YoutubeNerServer.Web;

public class HttpServer
{
    private readonly HttpListener _listener = new();
    private readonly IActorRef _manager;

    public HttpServer(IActorRef manager)
    {
        _manager = manager;
        _listener.Prefixes.Add("http://localhost:5050/");
    }

    public async Task StartAsync()
    {
        _listener.Start();
        Console.WriteLine("HTTP server started...");
        Logger.Log("HTTP server uspešno pokrenut na portu 5050.");

        while (true)
        {
            var context = await _listener.GetContextAsync();
            _ = Task.Run(() => HandleRequest(context));
        }
    }

    private async Task HandleRequest(HttpListenerContext context)
    {
        var requestId = Guid.NewGuid().ToString().Substring(0, 8);
        var videoId = context.Request.QueryString["id"];

        try
        {
            Logger.Log($"[{requestId}] Primljen zahtev za Video ID: '{videoId}' sa adrese: {context.Request.RemoteEndPoint}");

            if (string.IsNullOrWhiteSpace(videoId))
            {
                Logger.Log($"[{requestId}] Greška pri obradi: Prosleđen je prazan ili nevalidan Video ID.");
                context.Response.StatusCode = 400;
                context.Response.Close();
                return;
            }

            var result = await _manager.Ask<AnalysisResult>(new AnalyzeVideo(videoId));

            var json = System.Text.Json.JsonSerializer.Serialize(result);
            var buffer = Encoding.UTF8.GetBytes(json);

            context.Response.ContentType = "application/json";
            context.Response.ContentLength64 = buffer.Length;

            await context.Response.OutputStream.WriteAsync(buffer);
            context.Response.Close();

            Logger.Log($"[{requestId}] Zahtev uspešno obrađen. Vraćeno {result.CommentCount} komentara i {result.Entities.Count} entiteta za Video ID: {videoId}");
        }
        catch (Exception ex)
        {
            Logger.Log($"[{requestId}] KRITIČNA GREŠKA tokom obrade zahteva za Video ID '{videoId}': {ex.Message}");
            Console.WriteLine($"[HTTP ERROR] {ex.Message}");

            context.Response.StatusCode = 500;
            context.Response.Close();
        }
    }
}