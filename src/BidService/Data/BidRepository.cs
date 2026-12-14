using BidService.Models;
using Dapper;

namespace BidService.Data;

public class BidRepository(BidDbContext context): IBidRepository
{
    public async Task<Auction?> GetAuctionAsync(string auctionId)
    {
        return await context.DbConnection.QuerySingleOrDefaultAsync<Auction>(
        "select * from auctions", new {auctionId}
        );
    }
    
    public async Task<IEnumerable<Bid>> GetAllBidsAsync()
    {
        return await context.DbConnection.QueryAsync<Bid>(
            "select * from Bids"
        );
    }

    public async Task<Bid?> GetHighestBidAsync(string auctionId)
    {
        return await context.DbConnection.QuerySingleOrDefaultAsync<Bid>(
            """
            select * from bids
            where auctionid = @auctionId and bidstatus in (@Accepted, @AcceptedBelowReserve)
            order by amount desc
            limit 1
            """, new
            {
                auctionId,
                Accepted = (int)BidStatus.Accepted,
                AcceptedBelowReserve = (int)BidStatus.AcceptedBelowReserve
            }
        );
    }

    public async Task<Bid> InsertBidAsync(Bid bid)
    {
        await context.DbConnection.ExecuteAsync(
            """
            insert into bids (id, auctionid, bidder, bidtime, amount, bidstatus)
            values (@Id, @AuctionId, @Bidder, @BidTime, @Amount, @BidStatus)
            """, bid
        );
        return bid;
    }

    public async Task<IEnumerable<Bid>> GetBidsForAuctionAsync(string auctionId)
    {
        var bids = await context.DbConnection.QueryAsync<Bid>(
            """
            select * from bids
            where auctionid = @auctionId
            order by bidtime desc
            """, new { auctionId }
        );
        
        return bids;
    }
    
    public async Task<Auction> CreateAuctionAsync(Auction auction)
    {
        await context.DbConnection.ExecuteAsync(
            """
            insert into auctions (id, auctionend, seller, reserveprice)
            values (@Id, @AuctionEnd, @Seller, @ReservePrice)
            """, auction
        );
        
        return auction;
    }

    public async Task MarkAuctionFinishedAsync(string auctionId)
    {
        await context.DbConnection.ExecuteAsync(
            """
            update auctions set finished = true where id = @auctionId
            """, new { auctionId }
        );
    }

    public async Task<Bid?> GetWinningBidAsync(string auctionId)
    {
        return await context.DbConnection.QuerySingleOrDefaultAsync<Bid>(
            """
            select * from bids
            where auctionid = @auctionId and bidstatus = @Accepted
            order by amount desc
            limit 1
            """, new
            {
                auctionId,
                Accepted = (int)BidStatus.Accepted
            }
        );
    }

}