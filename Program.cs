using Akka.Actor;
using Akka.Configuration;
using YoutubeNerServer.Actors;
using YoutubeNerServer.Services;
using YoutubeNerServer.Web;

namespace YoutubeNerServer;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Starting system...");

        var config = ConfigurationFactory.ParseString(@"
            custom-dispatcher {
                type = Dispatcher
                executor = ""fork-join-executor""
                fork-join-executor {
                    parallelism-min = 2
                    parallelism-factor = 2.0
                    parallelism-max = 8
                }
                throughput = 100
            }");

        var system = ActorSystem.Create("YoutubeSystem", config);

        var manager = system.ActorOf(
            Props.Create(() => new VideoManagerActor())
                 .WithDispatcher("custom-dispatcher"),
            "video-manager"
        );

        DotNetEnv.Env.Load();

        string apiKey = Environment.GetEnvironmentVariable("YOUTUBE_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("[GREŠKA] 'YOUTUBE_API_KEY' nije pronađen! Proveri .env fajl.");
            return;
        }

        var youtubeClient = new YoutubeApiClient(apiKey);

        var videos = new List<string>
        {
            "dQw4w9WgXcQ",
            "Ks-_Mh1QhMc",
            "RgKAFK5djSk"
        };

        var polling = new YoutubePollingService(
            manager,
            youtubeClient,
            videos
        );

        polling.Start();
        Console.WriteLine("Rx polling started...");

        var server = new HttpServer(manager,polling);
        var serverTask = server.StartAsync();

        Console.WriteLine("Server started: http://localhost:5050");
        Console.WriteLine("Press ENTER to stop...");
        Console.ReadLine();

        Console.WriteLine("Shutting down...");
        await system.Terminate();
    }
}