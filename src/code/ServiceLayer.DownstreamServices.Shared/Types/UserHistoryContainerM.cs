using System.Collections.Generic;

namespace ServiceLayer.DownstreamServices.Shared.Types
{
    public class UserHistoryContainerM
    {
        public List<UserHistoryM> UserHistoryList { get; set; } = default!;
    }
}
