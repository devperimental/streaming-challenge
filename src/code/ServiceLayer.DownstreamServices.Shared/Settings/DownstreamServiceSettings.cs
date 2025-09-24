namespace ServiceLayer.DownstreamServices.Shared.Settings
{
    public class DownstreamServiceSettings
    {
        public string BaseUrl { get; set; } = default!;
        public string LayoutEndpoint { get; set; } = default!;
        public string RecommendationEndpoint { get; set; } = default!;
        public string UserHistoryEndpoint { get; set; } = default!;
        public string VideoLibraryEndpoint { get; set; } = default!;
    }
}
