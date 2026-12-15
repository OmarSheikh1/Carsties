using BidService.Data;
using BidService.Models;
using BidService.Services;

namespace BidService.Endpoints;

public static class BidEndpoints
{
    public static void MapBidEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/bids");

        group.MapPost("/", PlaceBid);
        group.MapGet("/{auctionId}", GetBidsForAuction);
        group.MapGet("/", GetAllBids);
        
        group.MapGet("/grpc/auction/{auctionId}", GetAuctionFromGrpc);
        
        group.MapGet("/grpc/auctions", GetAllAuctionsFromGrpc);
        
    }
    
    private static async Task<IResult> GetAllAuctionsFromGrpc(
        GrpcAuctionClient grpcClient)
    {
        var auctions = await grpcClient.GetAllAuctionsAsync();

        return Results.Ok(auctions);
    }
    
    private static IResult GetAuctionFromGrpc(
        string auctionId, GrpcAuctionClient grpcClient)
    {
        var auction = grpcClient.GetAuction(auctionId);

        return auction is null
            ? Results.NotFound()
            : Results.Ok(auction);
    }

    private static async Task<IResult> PlaceBid(string auctionId, int amount, IBidRepository repository)
    {
        var auction = await repository.GetAuctionAsync(auctionId);
        if (auction == null)
        {
            return Results.NotFound();
        }

        var bid = new Bid
        {
            AuctionId = auctionId,
            Bidder = "Unknown Bidder",
            Amount = amount
        };
        if (auction.AuctionEnd < DateTime.UtcNow || auction.Finished)
        {
            bid.BidStatus = BidStatus.Finished;
        }
        else
        {
            var highBid = await repository.GetHighestBidAsync(auctionId);
            if (highBid != null && amount <= highBid.Amount)
            {
                bid.BidStatus = BidStatus.TooLow;
            }
            else
            {
                bid.BidStatus = amount >= auction.ReservePrice
                    ? BidStatus.Accepted
                    : BidStatus.AcceptedBelowReserve;
            }
        }

        await repository.InsertBidAsync(bid);
        return Results.Ok(bid);
    }

    private static async Task<IResult> GetBidsForAuction(string auctionId, IBidRepository repository)
    {
        var bids = await repository.GetBidsForAuctionAsync(auctionId);
        return Results.Ok(bids);
    }
    private static async Task<IResult> GetAllBids(IBidRepository repository)
    {
        var bids = await repository.GetAllBidsAsync();
        return Results.Ok(bids);
    }
}