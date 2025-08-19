using AuctionService.Data;
using AuctionService.DTOs;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Middleware;
public class AuctionsRepository : IAuctions
{
    private readonly AuctionDbContext _context;
    private readonly IMapper _mapper;
    public AuctionsRepository(AuctionDbContext context, IMapper mapper)
    {
       _context = context;
       _mapper = mapper;
    }
    public async Task<List<AuctionDTO>> GetAuctions()
    {
        var auctions =await _context.Auctions
        .Include(x =>x.Item)
        .OrderBy(x =>x.Item.Make)
        .ToListAsync();

        return _mapper.Map<List<AuctionDTO>>(auctions);
    }
}