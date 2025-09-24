using Platform.Monitoring.Shared;
using ServiceLayer.DownstreamServices.Shared.Behaviours;
using ServiceLayer.DownstreamServices.Shared.Types;
using ServiceLayer.Shelf.Shared.Behaviours;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceLayer.Shelf        
{
    public class ShelfService : IShelfService
    {
        private IDownstreamServiceWrapper _downstreamServiceWrapper;
        private IPerformanceLogger _performanceLogger;
        
        public ShelfService(IDownstreamServiceWrapper downstreamServiceWrapper,
            IPerformanceLogger performanceLogger)
        {
            _downstreamServiceWrapper = downstreamServiceWrapper;
            _performanceLogger = performanceLogger;
        }

        public async Task<LayoutContainerM> GetLayout()
        {
            var logContext = new Dictionary<string, string> {  };

            var result = await _performanceLogger.LogPerformanceAsync(
                operationName: nameof(GetLayout),
                operation: () => _downstreamServiceWrapper.GetLayout(),
                logContext: logContext,
                warningThresholdMs: 500);

            return result;
        }

        public async Task<ShowDataM> GetShowData(string showId)
        {
            var logContext = new Dictionary<string, string> { { "showId", showId } };

            var result = await _performanceLogger.LogPerformanceAsync(
                operationName: nameof(GetLayout),
                operation: () => _downstreamServiceWrapper.GetShowData(showId),
                logContext: logContext,
                warningThresholdMs: 500);

            return result;
        }

        public async Task<ShowListM> GetTrendingShows()
        {
            var logContext = new Dictionary<string, string> { };

            var result = await _performanceLogger.LogPerformanceAsync(
                operationName: nameof(GetTrendingShows),
                operation: () => _downstreamServiceWrapper.GetTrendingShows(),
                logContext: logContext,
                warningThresholdMs: 500);

            return result;
        }

        public async Task<UserHistoryContainerM> GetUserHistory(string userId)
        {
            var logContext = new Dictionary<string, string> { { "userId", userId } };

            var result = await _performanceLogger.LogPerformanceAsync(
                operationName: nameof(GetUserHistory),
                operation: () => _downstreamServiceWrapper.GetUserHistory(userId),
                logContext: logContext,
                warningThresholdMs: 500);

            return result;
        }
    }
}
