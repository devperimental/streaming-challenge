using Microsoft.AspNetCore.Mvc;
using ServiceLayer.DownstreamServices.Shared.Types;
using ServiceLayer.Shelf.Shared.Behaviours;

namespace ShelfServiceApi.Controllers;

/// <summary>
/// ShelfController
/// </summary>
[ApiController]
[Route("shelf")]
[Produces("application/json")]
public class ShelfController : ControllerBase
{
    private readonly IShelfService _shelfService;

    /// <summary>
    /// ShelfController
    /// </summary>
    /// <param name="instrumentationHelper"></param>
    /// <param name="sanctionsService"></param>
    public ShelfController(IShelfService shelfService)
    {
        _shelfService = shelfService;
    }

    [HttpGet("layout")]
    [Produces("application/json", Type = typeof(LayoutContainerM))]
    public async Task<ActionResult<LayoutContainerM>> GetLayout()
    {
        var result = await _shelfService.GetLayout();
        return Ok(result);
    }

    [HttpGet("show/{showId}")]
    [Produces("application/json", Type = typeof(LayoutContainerM))]
    public async Task<ActionResult<LayoutContainerM>> GetShowData(string showId)
    {
        var result = await _shelfService.GetShowData(showId);
        return Ok(result);
    }

    [HttpGet("trending")]
    [Produces("application/json", Type = typeof(ShowListM))]
    public async Task<ActionResult<LayoutContainerM>> GetTrendingShows()
    {
        var result = await _shelfService.GetTrendingShows();
        return Ok(result);
    }

    [HttpGet("user-history/{userId}")]
    [Produces("application/json", Type = typeof(UserHistoryContainerM))]
    public async Task<ActionResult<UserHistoryContainerM>> GetUserHistory(string userId)
    {
        var result = await _shelfService.GetUserHistory(userId);
        return Ok(result);
    }
}
