namespace BidService.Models;

public class Bid
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    public string AuctionId { get; set; }
    
    public required string Bidder { get; set; }

    public DateTime BidTime { get; set; } = DateTime.UtcNow;
    
    public int Amount { get; set; }
    
    public BidStatus BidStatus { get; set; }
}

public enum BidStatus
{
    Accepted,
    AcceptedBelowReserve,
    TooLow,
    Finished
}