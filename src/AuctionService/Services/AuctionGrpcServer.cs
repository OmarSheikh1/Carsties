using AuctionService.Data;
using Grpc.Core;
using GrpcAuctionService;
using JasperFx.Events.Documents;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Services;

public class AuctionGrpcServer(AuctionDbContext dbContext) : GrpcAuction.GrpcAuctionBase
{
    public override async Task<GrpcAuctionResponse> getAuction(GetAuctionRequest request, ServerCallContext context)
    {
        var auction = await dbContext.Auctions.FindAsync(request.AuctionId)
                      ?? throw new RpcException(new Status(StatusCode.NotFound, "Auction not found"));

        return new GrpcAuctionResponse
        {
            Auction = new GrpcAuctionModel
            {
                Id = auction.Id,
                AuctionEnd = auction.AuctionEnd.ToString("o"),
                Seller = auction.Seller,
                ReservePrice = auction.ReservePrice,
                Finished = auction.Status != Entities.Status.Live
            }
        };
    }
    
    public override async Task<GrpcAuctionsResponse> getAllAuctions(
        GetAllAuctionsRequest request,
        ServerCallContext context)
    {
        var auctions = await EntityFrameworkQueryableExtensions
            .ToListAsync(
                dbContext.Auctions.AsNoTracking(),
                context.CancellationToken);

        var response = new GrpcAuctionsResponse();

        response.Auctions.AddRange(auctions.Select(auction =>
            new GrpcAuctionModel
            {
                Id = auction.Id.ToString(),
                AuctionEnd = auction.AuctionEnd.ToString("O"),
                Seller = auction.Seller,
                ReservePrice = auction.ReservePrice,
                Finished = auction.AuctionEnd <= DateTime.UtcNow
            }));

        return response;
    }
}