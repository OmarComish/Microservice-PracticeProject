using Microsoft.AspNetCore.Mvc;
using AuctionService.Middleware;
using AuctionService.DTOs;

namespace AuctionService.Controllers;

[ApiController]
[Route("api/[controller]/")]
public class AuctionsController: ControllerBase
{
    private readonly IAuctions _auctions;
    public AuctionsController( IAuctions auctions)
    {
       _auctions = auctions;
    }
    [HttpGet]
    public async Task<ActionResult<List<AuctionDTO>>> GetAllAuctions()
    {
        return await _auctions.GetAuctions();
    }
}