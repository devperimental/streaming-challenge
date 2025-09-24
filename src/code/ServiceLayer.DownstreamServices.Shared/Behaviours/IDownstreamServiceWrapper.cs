using ServiceLayer.DownstreamServices.Shared.Types;
using System.Threading.Tasks;

namespace ServiceLayer.DownstreamServices.Shared.Behaviours
{
    public interface IDownstreamServiceWrapper
    {
        public Task<LayoutContainerM> GetLayout();
        public Task<UserHistoryContainerM> GetUserHistory(string userId);
        public Task<ShowListM> GetTrendingShows();
        public Task<ShowDataM> GetShowData(string showId);
    }
}
