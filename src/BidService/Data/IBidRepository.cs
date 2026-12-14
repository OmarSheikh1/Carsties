using BidService.Models;

namespace BidService.Data;

public interface IBidRepository
{
    Task<Auction?> GetAuctionAsync(string auctionId);
    Task<Bid?> GetHighestBidAsync(string auctionId);
    Task<Bid> InsertBidAsync(Bid bid);
    Task<IEnumerable<Bid>> GetBidsForAuctionAsync(string auctionId);
    
    Task<IEnumerable<Bid>> GetAllBidsAsync();
   
    Task<Auction> CreateAuctionAsync(Auction auction);
    //Task MarkAuctionFinishedAsync(string auctionId);
    //Task<Bid?> GetWinningBidAsync(string auctionId);
}