using SteamAutoWishlister.Models;
using SteamAutoWishlister.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SteamAutoWishlister.Services
{
    public class SteamClient : ISteamClient
    {
        private readonly HttpClient _httpClient;
        private readonly AppArgs _args;
        private readonly IBotProtection _botProtection;

        public SteamClient(HttpClient httpClient, AppArgs args, IBotProtection botProtection)
        {
            _httpClient = httpClient;
            _args = args;
            _botProtection = botProtection;
        }

        public async Task<bool> AddToWishlist(int appId)
        {
            Console.Write($"Adding AppID {appId} to wishlist... ");

            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/addtowishlist");
            request.Headers.Referrer = new Uri($"https://store.steampowered.com/app/{appId}");

            request.Content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("appid", appId.ToString()),
                new KeyValuePair<string, string>("sessionid", _args.SessionId)
            });

            try
            {
                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Success");
                    Console.ResetColor();
                    return true;
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"HTTP {response.StatusCode}");
                Console.ResetColor();
                return false;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
                return false;
            }
        }

        public async Task<List<int>> GetDiscoveryQueue()
        {
            Console.Write("Generating new discovery queue... ");

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("sessionid", _args.SessionId),
                new KeyValuePair<string, string>("queuetype", "0")
            });

            try
            {
                var response = await _httpClient.PostAsync("/explore/generatenewdiscoveryqueue", content);
                response.EnsureSuccessStatusCode();

                var jsonString = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<DiscoveryQueueResponse>(jsonString);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"OK. Found {result?.Queue?.Count ?? 0} games.");
                Console.ResetColor();

                return result?.Queue ?? new List<int>();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"FAILED: {ex.Message}");
                Console.ResetColor();
                return new List<int>();
            }
        }
    }
}
