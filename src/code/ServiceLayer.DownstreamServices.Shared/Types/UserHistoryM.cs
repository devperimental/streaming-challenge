using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ServiceLayer.DownstreamServices.Shared.Types
{
    public class UserHistoryM
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; } = default!;
        [JsonPropertyName("watchHistory")]
        public List<WatchHistoryItemM> WatchHistory { get; set; } = default!;
    }
}
