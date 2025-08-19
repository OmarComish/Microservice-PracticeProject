using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using MongoDB.Entities;
using SearchService.Models;
using SearchService.RequestHelpers;

namespace SearchService.Controllers;

[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Item>>> SearchItems([FromQuery] SearchParams searchparams)
    {
        var query = DB.PagedSearch<Item, Item>();
       
        if (!string.IsNullOrEmpty(searchparams.SearchTerm))
        {
            query.Match(Search.Full, searchparams.SearchTerm).SortByTextScore();
        }

       //SORTING
        query = searchparams.OrderBy switch
        {
            "make" => query.Sort(x => x.Ascending(y => y.Make)),
            "new" => query.Sort(x => x.Descending(y => y.CreatedAt)),
            _ => query.Sort(x => x.Ascending(y =>y.AuctionEnd))
        };

        //FILTERING
        query = searchparams.FilterBy switch
        {
            "finished" => query.Match(x => x.AuctionEnd < DateTime.UtcNow),
            "endingSoon" => query.Match(x => x.AuctionEnd < DateTime.UtcNow.AddHours(5)
            && x.AuctionEnd > DateTime.UtcNow),
           _ => query.Match(x => x.AuctionEnd > DateTime.UtcNow)
        };

        if (!string.IsNullOrEmpty(searchparams.Seller))
        {
            query.Match(y =>y.Seller == searchparams.Seller);
        }

        if (!string.IsNullOrEmpty(searchparams.Winner))
        {
            query.Match(y =>y.Winner == searchparams.Winner);
        }

        //PAGINATION
        query.PageNumber(searchparams.PageNumber);
        query.PageSize(searchparams.PageSize);
        
        //EXECUTE QUERY
        var result = await query.ExecuteAsync();
        
        //RETURN RESULTS
        return Ok(new
        {
            results = result.Results,
            pageCount = result.PageCount,
            totalCount = result.TotalCount
        });
    }
}