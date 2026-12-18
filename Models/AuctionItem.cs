namespace LiveAuctionHub.Models
{
    public class AuctionItem
    {
        public string Title { get; set; } = "Vintage Rolex Submariner (1985)";
        public string Description { get; set; } = "Collector's edition in mint condition with original box and papers.";
        public decimal CurrentBid { get; set; } = 25000.00m;
        public string HighestBidder { get; set; } = "Starting Price";
        public List<BidHistory> History { get; set; } = new();

        // Server-synchronized state
        public bool HasStarted { get; set; } = false;
        public DateTime? EndTimeUtc { get; set; } = null;

        // Dynamically calculate remaining seconds from server UTC clock
        public int RemainingSeconds => (HasStarted && EndTimeUtc.HasValue)
            ? Math.Max(0, (int)(EndTimeUtc.Value - DateTime.UtcNow).TotalSeconds)
            : 0;

        public bool IsClosed => HasStarted && RemainingSeconds <= 0;
    }

    public class BidHistory
    {
        public string Bidder { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string TimeStamp { get; set; } = string.Empty;
    }
}