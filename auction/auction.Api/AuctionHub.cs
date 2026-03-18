using Microsoft.AspNetCore.SignalR;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.Text.RegularExpressions;

namespace auction.Api
{

    public class AuctionHub : Hub
    {
        /// <summary>
        /// משתמש מצטרף לקבוצת מכירה מסוימת
        /// </summary>
        public async Task JoinAuction(int auctionId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"auction_{auctionId}");

            // ✅ הודע לכולם שמשתמש חדש הצטרף
            await Clients.Group($"auction_{auctionId}")
                .SendAsync("UserJoined", new { auctionId, connectionId = Context.ConnectionId });
        }

        /// <summary>
        /// משתמש עוזב את המכירה
        /// </summary>
        public async Task LeaveAuction(int auctionId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"auction_{auctionId}");
        }

        /// <summary>
        /// התראה על הצעה חדשה (קריאה מה-Service)
        /// </summary>
        public async Task NewBidPlaced(int auctionId, decimal currentPrice)
        {
            await Clients.Group($"auction_{auctionId}")
                .SendAsync("NewBid", new
                {
                    auctionId,
                    currentPrice,
                    timestamp = DateTime.UtcNow
                });
        }

        /// <summary>
        /// התראה על סגירת מכירה
        /// </summary>
        public async Task AuctionClosed(int auctionId)
        {
            await Clients.Group($"auction_{auctionId}")
                .SendAsync("AuctionClosed", new { auctionId });
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
    //public class AuctionHub : Hub
    //{
    //    public async Task JoinAuction(int auctionId)
    //    {
    //        await Groups.AddToGroupAsync(Context.ConnectionId, $"auction_{auctionId}");
    //    }

    //    public async Task PlaceBid(int auctionId, decimal amount)
    //    {
    //        await Clients.Group($"auction_{auctionId}")
    //            .SendAsync("NewBid", new { auctionId, amount });
    //    }
    //}
}
