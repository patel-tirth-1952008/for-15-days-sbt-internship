using Microsoft.AspNetCore.SignalR;
using LiveAuctionHub.Models;

namespace LiveAuctionHub.Hubs
{
    public class AuctionHub : Hub
    {
        private static readonly AuctionItem _item = new AuctionItem();

        public async Task GetCurrentState()
        {
            await Clients.Caller.SendAsync("ReceiveAuctionState", _item);
        }

        public async Task SubmitBid(string bidderName, decimal bidAmount)
        {
            if (string.IsNullOrWhiteSpace(bidderName))
            {
                await Clients.Caller.SendAsync("BidRejected", "Please enter your name!");
                return;
            }

            // Reject bids if auction is closed
            if (_item.IsClosed)
            {
                await Clients.Caller.SendAsync("BidRejected", "Auction has already ended!");
                return;
            }

            // Validate bid amount
            if (bidAmount <= _item.CurrentBid)
            {
                await Clients.Caller.SendAsync("BidRejected", $"Bid must be higher than current bid (₹{_item.CurrentBid:N0})!");
                return;
            }

            // Update bid
            _item.CurrentBid = bidAmount;
            _item.HighestBidder = bidderName;
            _item.History.Insert(0, new BidHistory
            {
                Bidder = bidderName,
                Amount = bidAmount,
                TimeStamp = DateTime.Now.ToString("hh:mm:ss tt")
            });

            // Start or extend auction by 60 seconds from SERVER clock
            _item.HasStarted = true;
            _item.EndTimeUtc = DateTime.UtcNow.AddSeconds(60);

            // Broadcast synchronized state to ALL clients
            await Clients.All.SendAsync("ReceiveNewBid", _item);
        }
    }
}