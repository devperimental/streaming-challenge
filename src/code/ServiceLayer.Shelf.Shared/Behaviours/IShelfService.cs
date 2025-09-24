using ServiceLayer.DownstreamServices.Shared.Types;
using System.Threading.Tasks;

namespace ServiceLayer.Shelf.Shared.Behaviours
{
    public interface IShelfService
    {
        Task<LayoutContainerM> GetLayout();
        Task<UserHistoryContainerM> GetUserHistory(string userId);
        Task<ShowListM> GetTrendingShows();
        Task<ShowDataM> GetShowData(string showId);
    }
}
