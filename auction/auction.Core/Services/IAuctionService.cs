using auction.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace auction.Core.Services
{
    public interface IAuctionService
    {
        Task<bool> PlaceBid(int auctionId, decimal amount);
        Task<List<Auction>> GetAllAuctions();
        Task<Auction?> GetAuction(int id);
    }
}
