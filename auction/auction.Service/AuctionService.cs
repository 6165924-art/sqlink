using auction.Core.Entities;
using auction.Core.Services;
using auction.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using System;

namespace Service
{
    public class AuctionService : IAuctionService
    {
        private readonly AppDbContext _context;
        //private readonly IHubContext<AuctionHub> _hubContext;

        public AuctionService(AppDbContext context)//, IHubContext<AuctionHub> hubContext)
        {
            _context = context;
            //_hubContext = hubContext;
        }

        public async Task<List<Auction>> GetAllAuctions()
        {
            return await _context.Auctions.ToListAsync();
        }

        public async Task<Auction?> GetAuction(int id)
        {
            return await _context.Auctions.FindAsync(id);
        }

        public async Task<bool> PlaceBid(int auctionId, decimal amount)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var auction = await _context.Auctions.FindAsync(auctionId);

                if (auction == null || auction.Status == AuctionStatus.Closed)
                    return false;

                if (amount <= auction.CurrentPrice)
                    return false;

                auction.CurrentPrice = amount;

                _context.Bids.Add(new Bid
                {
                    AuctionId = auctionId,
                    Amount = amount,
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // ✅ שלח עדכון real-time לכל המשתמשים
                //await _hubContext.Clients.Group($"auction_{auctionId}")
                //    .SendAsync("NewBid", new
                //    {
                //        auctionId,
                //        currentPrice = amount,
                //        timestamp = DateTime.UtcNow
                //    });

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}

//using auction.Core.Entities;
//using auction.Core.Services;
//using auction.Data;
//using Microsoft.EntityFrameworkCore;
//using System;

//namespace Service
//{
//    public class AuctionService : IAuctionService
//    {
//        private readonly AppDbContext _context;

//        public AuctionService(AppDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<List<Auction>> GetAllAuctions()
//        {
//            return await _context.Auctions.ToListAsync();
//        }

//        public async Task<Auction?> GetAuction(int id)
//        {
//            return await _context.Auctions.FindAsync(id);
//        }

//        public async Task<bool> PlaceBid(int auctionId, decimal amount)
//        {
//            using var transaction = await _context.Database.BeginTransactionAsync();

//            var auction = await _context.Auctions.FindAsync(auctionId);
//            if (auction == null || auction.Status == AuctionStatus.Closed)
//                return false;

//            if (amount <= auction.CurrentPrice)
//                return false;

//            auction.CurrentPrice = amount;

//            _context.Bids.Add(new Bid
//            {
//                AuctionId = auctionId,
//                Amount = amount,
//                CreatedAt = DateTime.UtcNow
//            });

//            await _context.SaveChangesAsync();
//            await transaction.CommitAsync();

//            return true;
//        }
//    }
//}