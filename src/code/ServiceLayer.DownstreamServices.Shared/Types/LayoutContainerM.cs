using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ServiceLayer.DownstreamServices.Shared.Types
{
    public class LayoutContainerM
    {
        [JsonPropertyName("page")]
        public string Page { get; set; } = default!;
        [JsonPropertyName("title")] 
        public string Title { get; set; } = default!;
        [JsonPropertyName("layout")] 
        public List<LayoutItemM> Layout { get; set; } = default!;
    }
}
