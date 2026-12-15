using System.Globalization;
using BidService.Models;
using Grpc.Core;
using Grpc.Net.Client;
using GrpcAuctionService;

namespace BidService.Services;

public class GrpcAuctionClient(IConfiguration configuration)
{

    public async Task<List<Auction>> GetAllAuctionsAsync()
    {
        using var channel = GrpcChannel.ForAddress(
            configuration["GrpcAuctionServiceUrl"]!);

        var client = new GrpcAuction.GrpcAuctionClient(channel);

        var reply = await client.getAllAuctionsAsync(
            new GetAllAuctionsRequest());

        return reply.Auctions.Select(auction => new Auction
        {
            Id = auction.Id,
            AuctionEnd = DateTime.Parse(
                auction.AuctionEnd,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind),
            Seller = auction.Seller,
            ReservePrice = auction.ReservePrice,
            Finished = auction.Finished
        }).ToList();
    }
    
    public Auction? GetAuction(string auctionId)
    {
        using var channel = GrpcChannel.ForAddress(configuration["GrpcAuctionServiceUrl"]!);
        var client = new GrpcAuction.GrpcAuctionClient(channel);
        try
        {
            var reply = client.getAuction(new GetAuctionRequest { AuctionId = auctionId });

            return new Auction
            {
                Id = reply.Auction.Id,
                AuctionEnd = DateTime.Parse(reply.Auction.AuctionEnd, CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind),
                Seller = reply.Auction.Seller,
                Finished = reply.Auction.Finished
            };
        }
        catch (RpcException e) when(e.StatusCode!= StatusCode.NotFound)
        {
            Console.WriteLine($"gRPC Status: {e.StatusCode}");
            Console.WriteLine($"gRPC Error: {e.Status.Detail}");
            throw;
        }
    }
    
}