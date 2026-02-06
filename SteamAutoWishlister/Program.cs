using Microsoft.Extensions.DependencyInjection;
using SteamAutoWishlister.Models;
using SteamAutoWishlister.Services;
using SteamAutoWishlister.Services.Interfaces;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

public class Program
{
    private const string BaseUrl = "https://store.steampowered.com";
    private const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";

    static async Task Main(string[] args)
    {
        var appArgs = ParseArguments(args);
        if (!appArgs.IsValid())
        {
            Console.WriteLine("Usage: SteamAutoWishlister <sessionId> <steamLoginSecure> <queueCount>");
            return;
        }

        var services = ConfigureServices(appArgs);
        var serviceProvider = services.BuildServiceProvider();

        var steamClient = serviceProvider.GetRequiredService<ISteamClient>();
        var botProtection = serviceProvider.GetRequiredService<IBotProtection>();

        Console.WriteLine($"Starting bot for {appArgs.QueueCount} queues...\n");

        for (int i = 0; i < appArgs.QueueCount; i++)
        {
            Console.WriteLine($"\n--- Processing Cycle #{i + 1} of {appArgs.QueueCount} ---");

            var games = await steamClient.GetDiscoveryQueue();

            if (games.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Warning: Queue generation returned 0 games.");
                Console.ResetColor();

                await botProtection.HandleErrorBackoff();

                i--;
                continue;
            }

            Console.WriteLine($"Processing {games.Count} games...");
            foreach (var appId in games)
            {
                bool success = await steamClient.AddToWishlist(appId);

                await botProtection.RandomDelay(3000, 6000);
            }

            if (i < appArgs.QueueCount - 1)
            {
                await botProtection.HandleSuccessDelay();
            }
        }

        Console.WriteLine("\nWork done.");
    }

    private static AppArgs ParseArguments(string[] args)
    {
        if (args.Length < 3) return new AppArgs();

        int.TryParse(args[2], out int count);
        return new AppArgs
        {
            SessionId = args[0],
            SteamLoginSecure = args[1],
            QueueCount = count
        };
    }

    private static IServiceCollection ConfigureServices(AppArgs args)
    {
        var services = new ServiceCollection();

        services.AddSingleton(args);

        services.AddHttpClient<ISteamClient, SteamClient>(client =>
        {
            client.BaseAddress = new Uri(BaseUrl);
            client.DefaultRequestHeaders.Add("User-Agent", UserAgent);
            client.DefaultRequestHeaders.Add("Origin", BaseUrl);
        })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            var cookieContainer = new CookieContainer();
            cookieContainer.Add(new Uri(BaseUrl), new Cookie("sessionid", args.SessionId));
            cookieContainer.Add(new Uri(BaseUrl), new Cookie("steamLoginSecure", args.SteamLoginSecure));

            return new HttpClientHandler
            {
                CookieContainer = cookieContainer,
                UseCookies = true,
                AllowAutoRedirect = false
            };
        });

        services.AddSingleton<IBotProtection, BotProtection>();

        return services;
    }
}