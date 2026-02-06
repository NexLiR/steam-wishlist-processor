using System;
using System.Collections.Generic;
using System.Text;

namespace SteamAutoWishlister.Services.Interfaces
{
    public interface IBotProtection
    {
        Task RandomDelay(int miuMs, int maxMs);

        Task HandleErrorBackoff();
        Task HandleSuccessDelay();
    }
}
