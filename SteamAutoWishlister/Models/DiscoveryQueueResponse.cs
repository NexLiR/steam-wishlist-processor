using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SteamAutoWishlister.Models
{
    public class DiscoveryQueueResponse
    {
        [JsonPropertyName("queue")]
        public List<int> Queue { get; set; } = new List<int>();
    }
}
