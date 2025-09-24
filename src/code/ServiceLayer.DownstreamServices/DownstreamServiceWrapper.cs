using Microsoft.Extensions.Logging;
using Platform.Caching.Shared;
using ServiceLayer.DownstreamServices.Shared.Behaviours;
using ServiceLayer.DownstreamServices.Shared.Settings;
using ServiceLayer.DownstreamServices.Shared.Types;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceLayer.DownstreamServices
{
    public class DownstreamServiceWrapper : IDownstreamServiceWrapper
    {
        private readonly DownstreamServiceSettings _downstreamServiceSettings;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<DownstreamServiceWrapper> _logger;
        private readonly IAppCache _appCache;

        // TODO: Move to a configuration file 
        private double defaultCacheRetentionMinutes = 5.0;

        public DownstreamServiceWrapper(DownstreamServiceSettings downstreamServiceSettings,
            IHttpClientFactory httpClientFactory,
            ILogger<DownstreamServiceWrapper> logger,
            IAppCache appCache)
        {
            _downstreamServiceSettings = downstreamServiceSettings;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _appCache = appCache;

        }

        public async Task<LayoutContainerM> GetLayout()
        {
            var cacheKey = nameof(GetLayout);
            var response = default(LayoutContainerM);

            try
            {
                response = _appCache.GetValue<LayoutContainerM>(cacheKey);

                if (response == null)
                {
                    var url = _downstreamServiceSettings.LayoutEndpoint;
                    response = await SubmitRequest<LayoutContainerM>(url);
                    _appCache.Add(cacheKey, response, defaultCacheRetentionMinutes);
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error calling {url}", _downstreamServiceSettings.LayoutEndpoint);
            }
            
            return response!;
        }

        public async Task<ShowDataM> GetShowData(string showId)
        {
            var cacheKey = $"{nameof(GetShowData)}:{showId}";
            var response = default(ShowDataM);

            try
            {
                response = _appCache.GetValue<ShowDataM>(cacheKey);

                if (response == null)
                {
                    var url = string.Format(_downstreamServiceSettings.VideoLibraryEndpoint, showId);
                    response = await SubmitRequest<ShowDataM>(url);
                    _appCache.Add(cacheKey, response, defaultCacheRetentionMinutes);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling {url} for {showId}", _downstreamServiceSettings.VideoLibraryEndpoint, showId);
            }

            return response!;
        }

        public async Task<ShowListM> GetTrendingShows()
        {
            var cacheKey = nameof(GetTrendingShows);
            var response = default(ShowListM);

            try
            {
                response = _appCache.GetValue<ShowListM>(cacheKey);

                if (response == null)
                {
                    var url = _downstreamServiceSettings.RecommendationEndpoint;
                    var showList = await SubmitRequest<List<string>>(url);

                    response = new ShowListM
                    {
                        Shows = showList
                    };

                    _appCache.Add(cacheKey, response, defaultCacheRetentionMinutes);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling {url}", _downstreamServiceSettings.RecommendationEndpoint);
            }

            return response!;
        }

        public async Task<UserHistoryContainerM> GetUserHistory(string userId)
        {
            var cacheKey = $"{nameof(GetUserHistory)}:{userId}";
            var response = default(UserHistoryContainerM);

            try
            {
                response = _appCache.GetValue<UserHistoryContainerM>(cacheKey);

                if (response == null)
                {
                    var url = string.Format(_downstreamServiceSettings.UserHistoryEndpoint, userId);
                    
                    var list = await SubmitRequest<List<UserHistoryM>>(url);
                    response = new UserHistoryContainerM
                    {
                        UserHistoryList = list
                    };

                    _appCache.Add(cacheKey, response, defaultCacheRetentionMinutes);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling {url} for {userId}", _downstreamServiceSettings.UserHistoryEndpoint, userId);
            }

            return response!;
        }

        private async Task<TResponse> SubmitRequest<TResponse>(string url)
        {
            var responseContent = string.Empty;

            using (var client = _httpClientFactory.CreateClient(nameof(DownstreamServiceWrapper)))
            {
                client.BaseAddress = new Uri(_downstreamServiceSettings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(20);
                var message = new HttpRequestMessage(HttpMethod.Get, url);

                using var httpResponse = await client.SendAsync(message);
                var statusCode = httpResponse.StatusCode;

                if (statusCode == HttpStatusCode.OK)
                {
                    responseContent = await httpResponse.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new ApplicationException($"Non success {statusCode} returned in call to {url}");
                }

                var responseModel = JsonSerializer.Deserialize<TResponse>(responseContent);

                return responseModel!;
            }
        }
    }
}
