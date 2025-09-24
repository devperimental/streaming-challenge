using System.Text.Json.Serialization;

namespace ServiceLayer.DownstreamServices.Shared.Types
{
    public class WatchHistoryItemM
    {
        [JsonPropertyName("showId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string ShowId { get; set; } = default!;
        [JsonPropertyName("watchedAt")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string WatchedAt { get; set; } = default!;
        [JsonPropertyName("progress")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int? Progress { get; set; }
    }
}
