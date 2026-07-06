using Akka.Actor;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Web;
using YoutubeNerServer.Models;
using YoutubeNerServer.Services;

namespace YoutubeNerServer.Web;

public class HttpServer
{
    private readonly HttpListener _listener = new();
    private readonly IActorRef _manager;
    private readonly YoutubePollingService _pollingService;

    public HttpServer(IActorRef manager, YoutubePollingService pollingService)
    {
        _manager = manager;
        _listener.Prefixes.Add("http://localhost:5050/");
        _pollingService = pollingService;
    }

    public async Task StartAsync()
    {
        _listener.Start();
        Console.WriteLine("HTTP server started...");
        Logger.Log("HTTP server uspešno pokrenut na portu 5050.");

        while (true)
        {
            var context = await _listener.GetContextAsync();
            _ = Task.Run(() => HandleRequestAsync(context));
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext context)
    {
        string requestId = Guid.NewGuid().ToString().Substring(0, 8);
        var response = context.Response;

        try
        {
            var query = HttpUtility.ParseQueryString(context.Request.Url.Query);
            string videoId = query["id"];

            if (string.IsNullOrWhiteSpace(videoId))
            {
                Logger.Log($"[{requestId}] Greška pri obradi: Prosleđen je prazan ili nevalidan Video ID.");
                SendResponse(response, HttpStatusCode.BadRequest, new { Error = "Missing or invalid 'id' parameter." });
                return;
            }

            Logger.Log($"[{requestId}] Primljen zahtev za Video ID: '{videoId}' sa adrese: {context.Request.RemoteEndPoint}");

            // --- SADA OVO RADI JER SMO UBACILI POLjE ---
            _pollingService.AddVideoId(videoId);

            // Pitamo Akka aktora za trenutnu analizu (vraća cele komentare kako smo podesili)
            var result = await _manager.Ask<AnalysisResult>(new AnalyzeVideo(videoId), TimeSpan.FromSeconds(5));

            Logger.Log($"[{requestId}] Zahtev uspešno obrađen. Vraćeno {result.CommentCount} komentara za Video ID: {videoId}");
            SendResponse(response, HttpStatusCode.OK, result);
        }
        catch (Exception ex)
        {
            Logger.Log($"[{requestId}] Interna greška: {ex.Message}");
            SendResponse(response, HttpStatusCode.InternalServerError, new { Error = "Internal server error." });
        }
    }

    private void SendResponse(HttpListenerResponse response, HttpStatusCode status, object data)
    {
        response.StatusCode = (int)status;
        response.ContentType = "application/json";

        string json = JsonSerializer.Serialize(data);
        byte[] buffer = Encoding.UTF8.GetBytes(json);

        response.ContentLength64 = buffer.Length;
        using var output = response.OutputStream;
        output.Write(buffer, 0, buffer.Length);
    }
}