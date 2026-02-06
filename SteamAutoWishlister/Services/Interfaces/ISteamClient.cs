using System;
using System.Collections.Generic;
using System.Text;

namespace SteamAutoWishlister.Services.Interfaces
{
    public interface ISteamClient
    {
        Task<List<int>> GetDiscoveryQueue();
        Task<bool> AddToWishlist(int appId);
    }
}
