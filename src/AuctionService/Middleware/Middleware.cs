using AuctionService.DTOs;

namespace AuctionService.Middleware;
public interface IAuctions
{
    Task<List<AuctionDTO>> GetAuctions();
}