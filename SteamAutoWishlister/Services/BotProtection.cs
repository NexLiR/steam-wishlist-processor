using SteamAutoWishlister.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SteamAutoWishlister.Services
{
    public class BotProtection : IBotProtection
    {
        private readonly Random _random = new Random();

        private const int BaseMinDelay = 20000;
        private const int BaseMaxDelay = 30000;

        private int _errorMultiplier = 1;

        public async Task HandleErrorBackoff()
        {
            int currentMin = BaseMinDelay * _errorMultiplier;
            int currentMax = BaseMaxDelay * _errorMultiplier;

            int delay = _random.Next(currentMin, currentMax);

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"[Anti-Bot] Error detected. Backing off for {delay / 1000} sec. (Multiplier: x{_errorMultiplier})");
            Console.ResetColor();

            await Task.Delay(delay);

            _errorMultiplier *= 2;

            if (_errorMultiplier > 32) _errorMultiplier = 32;
        }

        public async Task HandleSuccessDelay()
        {
            if (_errorMultiplier > 1)
            {
                Console.WriteLine("[Anti-Bot] Connection stable. Resetting backoff timer.");
                _errorMultiplier = 1;
            }

            int delay = _random.Next(BaseMinDelay, BaseMaxDelay);
            Console.WriteLine($"[Anti-Bot] Queue finished. Resting for {delay / 1000} sec before next queue...");
            await Task.Delay(delay);
        }

        public async Task RandomDelay(int miuMs, int maxMs)
        {
            int delay = _random.Next(miuMs, maxMs);
            await Task.Delay(delay);
        }
    }
}
