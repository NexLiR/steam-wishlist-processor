using System;
using System.Collections.Generic;
using System.Text;

namespace SteamAutoWishlister.Models
{
    public class AppArgs
    {
        public string SessionId { get; set; }
        public string SteamLoginSecure { get; set; }
        public int QueueCount { get; set; }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(SessionId) && !string.IsNullOrEmpty(SteamLoginSecure) && QueueCount > 0;
        }
    }
}
