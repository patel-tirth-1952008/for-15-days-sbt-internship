using Microsoft.AspNetCore.SignalR;
using LiveAuctionHub.Models;

namespace LiveAuctionHub.Hubs
{
    public class AuctionHub : Hub
    {
        // Static in-memory auction data shared across all connected users
        private static AuctionItem _item = new AuctionItem();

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

            if (bidAmount <= _item.CurrentBid)
            {
                await Clients.Caller.SendAsync("BidRejected", $"Bid must be higher than current bid (₹{_item.CurrentBid:N0})!");
                return;
            }

            // Update highest bid
            _item.CurrentBid = bidAmount;
            _item.HighestBidder = bidderName;
            _item.History.Insert(0, new BidHistory
            {
                Bidder = bidderName,
                Amount = bidAmount,
                TimeStamp = DateTime.Now.ToString("hh:mm:ss tt")
            });

            // Broadcast the new bid to ALL connected users simultaneously
            await Clients.All.SendAsync("ReceiveNewBid", _item);
        }
    }
}